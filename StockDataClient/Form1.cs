using LiveChartsCore;
using LiveChartsCore.Drawing;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.VisualElements;
using LiveChartsCore.SkiaSharpView.WinForms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Npgsql;
using NpgsqlTypes;
using SkiaSharp;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.IO.Compression;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace StockDataClient
{
    public partial class Form1 : Form
    {
        private BackgroundWorker backgroundWorker;
        private string connectionString;
        private string lastTsCode; // Store the last selected stock code
        private CoreWebView2Environment sharedEnvironment; // Single shared environment
        private readonly object webViewLock = new(); // Synchronization lock
        private Dictionary<string, string> siteTemplates; // Loaded from sites.json
        private Dictionary<string, string> tableAliases; // Loaded from database.json
        private Dictionary<string, Dictionary<string, string>> fieldTypes; // Loaded from database.json
        private List<string> tableNames; // Loaded from database.json
        private PolarChart polarChart;
        private System.Windows.Forms.Timer refreshTimer;
        private System.Windows.Forms.Timer dppjTimer;

        private string conceptApiUrl = "https://dq.10jqka.com.cn/fuyao/hot_list_data/out/hot_list/v1/plate?type=concept";
        private string industryApiUrl = "https://dq.10jqka.com.cn/fuyao/hot_list_data/out/hot_list/v1/plate?type=industry";
        private Dictionary<string, List<string>> plateMapping;

        private List<string> cacheCodes; // For loading cached stocks
        private const string CacheFilePath = "cached_stocks.json";

        public Form1()
        {
            InitializeComponent();

            InitializePolarChart();

            InitializeDataGridView();

            InitializeConditionsDGV();

            InitializeBackgroundWork();

            InitializeHotPlatesRefresh();

            InitializeDppjRefresh();
        }

        private void InitializeDppjRefresh()
        {
            labelDppj.Text = "大盘评分: 加载中...";
            dppjTimer = new System.Windows.Forms.Timer { Interval = 60000 }; // 每分钟
            dppjTimer.Tick += async (s, e) => await UpdateDppjAsync();
            dppjTimer.Start();

            // 初始加载
            Task.Run(() => UpdateDppjAsync());
        }

        private async Task UpdateDppjAsync()
        {
            try
            {
                using var client = new HttpClient();
                client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/140.0.0.0 Safari/537.36");
                client.DefaultRequestHeaders.Add("Accept-Encoding", "gzip, deflate, br, zstd");
                client.DefaultRequestHeaders.Add("Accept-Language", "zh-CN,zh;q=0.9");
                client.DefaultRequestHeaders.Add("Referer", "https://data.hexin.cn/");

                using var response = await client.GetAsync("https://data.hexin.cn/market/rsi/");
                response.EnsureSuccessStatusCode();

                // 解压缩响应
                string html;
                using (var stream = await response.Content.ReadAsStreamAsync())
                {
                    if (response.Content.Headers.ContentEncoding.Any(x => x.ToLower() == "gzip"))
                    {
                        using var gzipStream = new System.IO.Compression.GZipStream(stream, System.IO.Compression.CompressionMode.Decompress);
                        using var reader = new StreamReader(gzipStream, Encoding.UTF8);
                        html = await reader.ReadToEndAsync();
                    }
                    else
                    {
                        using var reader = new StreamReader(stream, Encoding.UTF8);
                        html = await reader.ReadToEndAsync();
                    }
                }

                // 改进正则表达式，精确匹配 pmfx_pf 的 JSON 对象
                var match = Regex.Match(html, @"var pmfx_pf\s*=\s*(\{[\s\S]*?\})\s*(?:;|$)", RegexOptions.Singleline);
                if (match.Success)
                {
                    string jsonStr = match.Groups[1].Value.Split('\n').First().TrimEnd(';'); // 移除末尾分号
                    try
                    {
                        var dict = JsonSerializer.Deserialize<Dictionary<string, string>>(jsonStr);
                        if (dict.TryGetValue("zhpf", out string value))
                        {
                            double zhpf = double.Parse(value);
                            File.WriteAllText("zhpf_cache.json", jsonStr); // 保存缓存
                            Invoke(new Action(() =>
                            {
                                labelDppj.Text = $"综合强度: {zhpf}";
                            }));
                            return;
                        }
                        throw new Exception("未找到 zhpf 值");
                    }
                    catch (JsonException jsonEx)
                    {
                        throw new Exception($"JSON 解析失败: {jsonEx.Message}");
                    }
                }
                throw new Exception("未找到 pmfx_pf 数据");
            }
            catch (Exception ex)
            {
                Invoke(new Action(() =>
                {
                    if (File.Exists("zhpf_cache.json"))
                    {
                        try
                        {
                            var cachedJson = File.ReadAllText("zhpf_cache.json");
                            var cachedDict = JsonSerializer.Deserialize<Dictionary<string, string>>(cachedJson);
                            double cachedZhpf = double.Parse(cachedDict["zhpf"]);
                            labelDppj.Text = $"综合强度: {cachedZhpf} (缓存)";
                            MessageBox.Show($"请求失败: {ex.Message}。已加载缓存数据。", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        catch (Exception cacheEx)
                        {
                            labelDppj.Text = "综合强度: 错误 - 缓存无效";
                            MessageBox.Show($"请求失败: {ex.Message}。缓存解析失败: {cacheEx.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        labelDppj.Text = "综合强度: 错误 - 无缓存";
                        MessageBox.Show($"请求失败: {ex.Message}。无缓存数据可用。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }));
            }
        }

        private async Task<string> GetSessionCookieAsync()
        {
            try
            {
                var handler = new HttpClientHandler
                {
                    UseCookies = true,
                    CookieContainer = new CookieContainer()
                };
                using var client = new HttpClient(handler);
                client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/140.0.0.0 Safari/537.36");
                client.DefaultRequestHeaders.Add("Accept", "*/*");
                client.DefaultRequestHeaders.Add("Accept-Encoding", "gzip, deflate, br, zstd");
                client.DefaultRequestHeaders.Add("Accept-Language", "zh-CN,zh;q=0.9");
                client.DefaultRequestHeaders.Add("Referer", "https://q.10jqka.com.cn/");

                // 尝试访问主页或登录页面
                var response = await client.GetAsync("https://q.10jqka.com.cn/");
                response.EnsureSuccessStatusCode();

                // 获取 CookieContainer 中的所有 Cookie
                var cookies = handler.CookieContainer.GetCookies(new Uri("https://q.10jqka.com.cn")).Cast<Cookie>();
                var cookieString = string.Join("; ", cookies.Select(c => $"{c.Name}={c.Value}"));
                Console.WriteLine($"获取到的 Cookie: {cookieString}");
                return cookieString;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"获取 Cookie 失败: {ex.Message}");
                return string.Empty; // 返回空字符串，避免抛出异常
            }
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            splitContainer.SplitterDistance = dataGridView.Size.Width + 10;

            // Load database configuration from database.json
            try
            {
                string dbJsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "database.json");
                if (!File.Exists(dbJsonPath))
                {
                    MessageBox.Show("database.json not found. Please ensure the configuration file exists.", "Configuration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string dbJson = File.ReadAllText(dbJsonPath);
                var dbConfig = JsonSerializer.Deserialize<DatabaseConfig>(dbJson);
                if (dbConfig?.Tables == null || !dbConfig.Tables.Any())
                {
                    MessageBox.Show("No tables defined in database.json.", "Configuration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                tableAliases = dbConfig.Tables.ToDictionary(t => t.Name, t => t.Alias);
                tableNames = dbConfig.Tables.Select(t => t.Name).ToList();
                fieldTypes = dbConfig.Tables.ToDictionary(
                    t => t.Alias,
                    t => t.Fields.ToDictionary(f => f.Name, f => f.Type)
                );

                var tableCol = (DataGridViewComboBoxColumn)conditionsDGV.Columns["Table"];
                tableCol.DataSource = tableNames;
                var otherTableCol = (DataGridViewComboBoxColumn)conditionsDGV.Columns["OtherTable"];
                otherTableCol.DataSource = tableNames;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load database.json: {ex.Message}", "Configuration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Load site templates from sites.json
            try
            {
                string siteJsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sites.json");
                if (!File.Exists(siteJsonPath))
                {
                    MessageBox.Show("sites.json not found. Please ensure the configuration file exists.", "Configuration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string siteJson = File.ReadAllText(siteJsonPath);
                var siteConfig = JsonSerializer.Deserialize<SiteConfig>(siteJson);
                if (siteConfig?.Sites == null || !siteConfig.Sites.Any())
                {
                    MessageBox.Show("No sites defined in sites.json.", "Configuration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                siteTemplates = siteConfig.Sites.ToDictionary(s => s.Name, s => s.UrlTemplate);

                tabControl.Controls.Clear();
                foreach (var site in siteConfig.Sites)
                {
                    var tabPage = new TabPage
                    {
                        Name = $"tabPage{site.Name.Replace(" ", "")}",
                        Text = site.Name,
                        Padding = new System.Windows.Forms.Padding(3),
                        UseVisualStyleBackColor = true
                    };

                    var webView = new WebView2
                    {
                        Name = $"webView{site.Name.Replace(" ", "")}",
                        AllowExternalDrop = true,
                        CreationProperties = null,
                        DefaultBackgroundColor = Color.White,
                        Dock = DockStyle.Fill,
                        Location = new Point(3, 3),
                        ZoomFactor = 1D
                    };

                    tabPage.Controls.Add(webView);
                    tabControl.Controls.Add(tabPage);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load sites.json: {ex.Message}", "Configuration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Check WebView2 Runtime
            try
            {
                string webView2Version = CoreWebView2Environment.GetAvailableBrowserVersionString();
                if (string.IsNullOrEmpty(webView2Version))
                {
                    MessageBox.Show("Microsoft Edge WebView2 Runtime not detected. Please install it from https://developer.microsoft.com/en-us/microsoft-edge/webview2/. Pages will open in the default browser.", "WebView2 Runtime Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    Console.WriteLine($"WebView2 Runtime version: {webView2Version}");
                    sharedEnvironment = await CoreWebView2Environment.CreateAsync();
                    Console.WriteLine("Shared WebView2 environment created successfully");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to check WebView2 Runtime: {ex.Message}. Pages will open in the default browser.", "Initialization Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Console.WriteLine($"WebView2 Runtime check exception: {ex}");
            }

            // 自动测试连接并加载板块数据
            try
            {
                string connStr = BuildConnectionString();
                using var conn = new NpgsqlConnection(connStr);
                await conn.OpenAsync();
                //MessageBox.Show("Connection successful!", "Test", MessageBoxButtons.OK, MessageBoxIcon.Information);

                using var cmd = new NpgsqlCommand("SELECT MAX(trade_date) FROM daily_key_tech_factors", conn);
                var maxDateObj = await cmd.ExecuteScalarAsync();
                if (maxDateObj != null && maxDateObj != DBNull.Value)
                {
                    DateTime maxDate = (DateTime)maxDateObj;
                    dateTimePickerStart.Value = maxDate;
                    dateTimePickerEnd.Value = maxDate;
                }

                // 加载板块ComboBox
                LoadPlateCombos(connStr);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Connection failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // 尝试加载缓存的股票列表
            if (File.Exists(CacheFilePath))
            {
                try
                {
                    string json = File.ReadAllText(CacheFilePath);
                    List<string> cached = JsonSerializer.Deserialize<List<string>>(json);
                    if (cached != null && cached.Count > 0)
                    {
                        DialogResult result = MessageBox.Show("是否重新加载缓存的股票？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (result == DialogResult.Yes)
                        {
                            // 清空条件和板块选择
                            conditionsDGV.Rows.Clear();
                            ComboBox[] plateCombos = { comboIndustry, comboConcept, comboStyle, comboIndex, comboRegion, comboCustom };
                            foreach (var combo in plateCombos)
                            {
                                combo.SelectedIndex = 0; // "All"
                            }

                            // 设置缓存代码并启动背景工作
                            cacheCodes = cached;
                            connectionString = BuildConnectionString();
                            backgroundWorker.RunWorkerAsync();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"加载缓存失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            splitContainer.SplitterDistance = dataGridView.Size.Width + 10;

            panelHotPlates.Size = new Size(dataGridView.Width, panelHotPlates.Height);
            hotPlatesDGV.Size = new Size(dataGridView.Width - 6, hotPlatesDGV.Height);
        }

        #region DataGridView code
        private void InitializeDataGridView()
        {
            // DataGridView settings
            dataGridView.RowHeadersVisible = false;
            dataGridView.ReadOnly = true;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToResizeRows = false;
            dataGridView.SelectionChanged += DataGridView_SelectionChanged;
        }

        private async void DataGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count == 0)
            {
                labelSelectedPlates.Text = ""; // 清空Label
                return;
            }
            string tsCode = dataGridView.SelectedRows[0].Cells["ts_code"].Value?.ToString();
            if (string.IsNullOrEmpty(tsCode))
            {
                labelSelectedPlates.Text = "";
                return;
            }
            await UpdateSelectedPlatesLabel(tsCode); // 新增调用

            tsCode = tsCode.Split('.').First();
            lastTsCode = tsCode;
            await LoadWebPagesForStock(tsCode);
            await LoadPolarChartForStockAsync(tsCode);

        }
        #endregion

        #region Conditions code
        private void InitializeConditionsDGV()
        {
            // Conditions DGV settings
            var logicCol = new DataGridViewComboBoxColumn
            {
                Name = "Logic",
                HeaderText = "Logical Operator",
                DataSource = new string[] { "", "AND", "OR" },
                FlatStyle = FlatStyle.Flat
            };
            var tableCol = new DataGridViewComboBoxColumn
            {
                Name = "Table",
                HeaderText = "Table",
                FlatStyle = FlatStyle.Flat
            };
            var fieldCol = new DataGridViewComboBoxColumn
            {
                Name = "Field",
                HeaderText = "Field",
                FlatStyle = FlatStyle.Flat
            };
            var opCol = new DataGridViewComboBoxColumn
            {
                Name = "Op",
                HeaderText = "Operator",
                DataSource = new string[] { ">", "<", ">=", "<=", "=", "LIKE" },
                FlatStyle = FlatStyle.Flat
            };
            var otherTableCol = new DataGridViewComboBoxColumn
            {
                Name = "OtherTable",
                HeaderText = "Other Table",
                FlatStyle = FlatStyle.Flat
            };
            var otherFieldCol = new DataGridViewComboBoxColumn
            {
                Name = "OtherField",
                HeaderText = "Other Field",
                FlatStyle = FlatStyle.Flat
            };
            var calcOpCol = new DataGridViewComboBoxColumn
            {
                Name = "CalcOp",
                HeaderText = "Calc Op",
                DataSource = new string[] { "", "*", "/", "+", "-" },
                FlatStyle = FlatStyle.Flat
            };
            var valueCol = new DataGridViewTextBoxColumn
            {
                Name = "Value",
                HeaderText = "Value"
            };

            conditionsDGV.Columns.Add(logicCol);
            conditionsDGV.Columns.Add(tableCol);
            conditionsDGV.Columns.Add(fieldCol);
            conditionsDGV.Columns.Add(opCol);
            conditionsDGV.Columns.Add(otherTableCol);
            conditionsDGV.Columns.Add(otherFieldCol);
            conditionsDGV.Columns.Add(calcOpCol);
            conditionsDGV.Columns.Add(valueCol);

            conditionsDGV.RowHeadersVisible = false;
            conditionsDGV.CellValueChanged += ConditionsDGV_CellValueChanged;
            conditionsDGV.AllowUserToAddRows = false;
            conditionsDGV.AllowUserToResizeRows = false;
            conditionsDGV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            conditionsDGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // 确保整行选中
            conditionsDGV.MultiSelect = true; // 允许多行选择
        }

        private void ConditionsDGV_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (e.ColumnIndex == conditionsDGV.Columns["Table"].Index)
            {
                string selectedTable = (string)conditionsDGV.Rows[e.RowIndex].Cells["Table"].Value;
                if (string.IsNullOrEmpty(selectedTable)) return;

                string alias = tableAliases[selectedTable];
                if (fieldTypes.ContainsKey(alias))
                {
                    var fieldCell = (DataGridViewComboBoxCell)conditionsDGV.Rows[e.RowIndex].Cells["Field"];
                    fieldCell.DataSource = fieldTypes[alias].Keys.ToArray();
                    fieldCell.Value = null;
                }

                conditionsDGV.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            }
            else if (e.ColumnIndex == conditionsDGV.Columns["OtherTable"].Index)
            {
                string selectedOtherTable = (string)conditionsDGV.Rows[e.RowIndex].Cells["OtherTable"].Value;
                if (string.IsNullOrEmpty(selectedOtherTable)) return;

                string otherAlias = tableAliases[selectedOtherTable];
                if (fieldTypes.ContainsKey(otherAlias))
                {
                    var otherFieldCell = (DataGridViewComboBoxCell)conditionsDGV.Rows[e.RowIndex].Cells["OtherField"];
                    otherFieldCell.DataSource = fieldTypes[otherAlias].Keys.ToArray();
                    otherFieldCell.Value = null;
                }

                conditionsDGV.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            }
        }

        private void buttonAddCondition_Click(object sender, EventArgs e)
        {
            int index = conditionsDGV.Rows.Add();
            conditionsDGV.Rows[index].Cells["Logic"].Value = "";
        }

        private void buttonDeleteCondition_Click(object sender, EventArgs e)
        {
            if (conditionsDGV.SelectedRows.Count > 0)
            {
                // 弹出确认提示框
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete the selected row(s)?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        foreach (DataGridViewRow row in conditionsDGV.SelectedRows.Cast<DataGridViewRow>().ToList())
                        {
                            if (!row.IsNewRow)
                            {
                                conditionsDGV.Rows.Remove(row);
                            }
                        }
                        conditionsDGV.Refresh(); // 强制刷新界面
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Failed to delete row: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a row to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void buttonSaveConditions_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "JSON Files (*.json)|*.json",
                Title = "Save Conditions"
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                List<Condition> conditions = new List<Condition>();
                foreach (DataGridViewRow row in conditionsDGV.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        conditions.Add(new Condition
                        {
                            Logic = row.Cells["Logic"].Value?.ToString() ?? "",
                            Table = row.Cells["Table"].Value?.ToString() ?? "",
                            Field = row.Cells["Field"].Value?.ToString() ?? "",
                            Op = row.Cells["Op"].Value?.ToString() ?? "",
                            OtherTable = row.Cells["OtherTable"].Value?.ToString() ?? "",
                            OtherField = row.Cells["OtherField"].Value?.ToString() ?? "",
                            CalcOp = row.Cells["CalcOp"].Value?.ToString() ?? "",
                            Value = row.Cells["Value"].Value?.ToString() ?? ""
                        });
                    }
                }

                string json = JsonSerializer.Serialize(conditions, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(saveDialog.FileName, json);
                MessageBox.Show("Conditions saved successfully!", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void buttonLoadConditions_Click(object sender, EventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog
            {
                Filter = "JSON Files (*.json)|*.json",
                Title = "Load Conditions"
            };

            if (openDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string json = File.ReadAllText(openDialog.FileName);
                    List<Condition> conditions = JsonSerializer.Deserialize<List<Condition>>(json) ?? new List<Condition>();

                    conditionsDGV.Rows.Clear();
                    foreach (var cond in conditions)
                    {
                        int index = conditionsDGV.Rows.Add();
                        conditionsDGV.Rows[index].Cells["Logic"].Value = cond.Logic;
                        conditionsDGV.Rows[index].Cells["Table"].Value = cond.Table;
                        conditionsDGV.Rows[index].Cells["Field"].Value = cond.Field;
                        conditionsDGV.Rows[index].Cells["Op"].Value = cond.Op;
                        conditionsDGV.Rows[index].Cells["OtherTable"].Value = cond.OtherTable;
                        conditionsDGV.Rows[index].Cells["OtherField"].Value = cond.OtherField;
                        conditionsDGV.Rows[index].Cells["CalcOp"].Value = cond.CalcOp;
                        conditionsDGV.Rows[index].Cells["Value"].Value = cond.Value;

                        if (!string.IsNullOrEmpty(cond.Table))
                        {
                            string alias = tableAliases[cond.Table];
                            if (fieldTypes.ContainsKey(alias))
                            {
                                var fieldCell = (DataGridViewComboBoxCell)conditionsDGV.Rows[index].Cells["Field"];
                                fieldCell.DataSource = fieldTypes[alias].Keys.ToArray();
                            }
                        }

                        if (!string.IsNullOrEmpty(cond.OtherTable))
                        {
                            string otherAlias = tableAliases[cond.OtherTable];
                            if (fieldTypes.ContainsKey(otherAlias))
                            {
                                var otherFieldCell = (DataGridViewComboBoxCell)conditionsDGV.Rows[index].Cells["OtherField"];
                                otherFieldCell.DataSource = fieldTypes[otherAlias].Keys.ToArray();
                            }
                        }
                    }
                    MessageBox.Show("Conditions loaded successfully!", "Load", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Load failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        #endregion

        private void buttonTestConnection_Click(object sender, EventArgs e)
        {
            try
            {
                string connStr = BuildConnectionString();
                using var conn = new NpgsqlConnection(connStr);
                conn.Open();
                MessageBox.Show("Connection successful!", "Test", MessageBoxButtons.OK, MessageBoxIcon.Information);

                using var cmd = new NpgsqlCommand("SELECT MAX(trade_date) FROM daily_key_tech_factors", conn);
                var maxDateObj = cmd.ExecuteScalar();
                if (maxDateObj != null && maxDateObj != DBNull.Value)
                {
                    DateTime maxDate = (DateTime)maxDateObj;
                    dateTimePickerStart.Value = maxDate;
                    dateTimePickerEnd.Value = maxDate;
                }

                // 新增：加载板块ComboBox
                LoadPlateCombos(connStr);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Connection failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region Block code
        // 新增方法：加载板块ComboBox数据
        private void LoadPlateCombos(string connStr)
        {
            string[] plateTypes = { "industry", "concept", "style", "index", "region", "custom" };
            ComboBox[] plateCombos = { comboIndustry, comboConcept, comboStyle, comboIndex, comboRegion, comboCustom };

            for (int i = 0; i < plateTypes.Length; i++)
            {
                plateCombos[i].Items.Clear();
                plateCombos[i].Items.Add("All");

                try
                {
                    using var conn = new NpgsqlConnection(connStr);
                    conn.Open();
                    using var cmd = new NpgsqlCommand($"SELECT DISTINCT plate_name FROM stock_plate_mapping WHERE plate_type = @plate_type ORDER BY plate_name ASC", conn);
                    cmd.Parameters.AddWithValue("@plate_type", plateTypes[i]);
                    using var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        plateCombos[i].Items.Add(reader.GetString(0));
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to load {plateTypes[i]} plates: {ex.Message}", "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                plateCombos[i].SelectedIndex = 0; // 默认All
            }
        }
        // 新增方法：更新选中股票的板块信息Label
        private async Task UpdateSelectedPlatesLabel(string tsCode)
        {
            try
            {
                string connStr = BuildConnectionString();
                using var conn = new NpgsqlConnection(connStr);
                await conn.OpenAsync();

                string sql = @"SELECT plate_type, plate_name 
                              FROM stock_plate_mapping 
                              WHERE ts_code = @ts_code 
                              ORDER BY plate_type, plate_name";
                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ts_code", tsCode);

                var plates = new Dictionary<string, List<string>>();
                string[] plateTypes = { "industry", "region", "style", "index", "custom", "concept" };
                foreach (var type in plateTypes)
                {
                    plates[type] = [];
                }

                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    string plateType = reader.GetString(0);
                    string plateName = reader.GetString(1);
                    if (plates.ContainsKey(plateType))
                    {
                        plates[plateType].Add(plateName);
                    }
                }

                // 构建显示文本
                var plateText = new System.Text.StringBuilder("");
                bool hasPlates = false;
                foreach (var type in plateTypes)
                {
                    if (plates[type].Count > 0)
                    {
                        if (hasPlates)
                            plateText.Append("; ");
                        if (type == "concept" || type == "index")
                            plateText.Append($"\n{type}: {string.Join(", ", plates[type])}");
                        else
                            plateText.Append($"{type}: {string.Join(", ", plates[type])}");
                        hasPlates = true;
                    }
                }

                labelSelectedPlates.Text = hasPlates ? plateText.ToString() : "";
            }
            catch (Exception ex)
            {
                labelSelectedPlates.Text = "Selected Plates: Error";
                MessageBox.Show($"Failed to load plate names: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        private void buttonLoadData_Click(object sender, EventArgs e)
        {
            // 检查是否有任意板块选择（非"All”）
            ComboBox[] plateCombos = { comboIndustry, comboConcept, comboStyle, comboIndex, comboRegion, comboCustom };
            bool hasPlateSelection = plateCombos.Any(combo => combo.SelectedItem?.ToString() != "All");

            // 如果没有组合条件且没有板块选择，弹出提示
            if (conditionsDGV.Rows.Count == 0 && !hasPlateSelection)
            {
                MessageBox.Show("No conditions or plates selected! Please add conditions or select at least one plate.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 如果正在查询，直接返回
            if (backgroundWorker.IsBusy) return;

            // 显示进度条并清空DataGridView
            progressBar.Style = ProgressBarStyle.Marquee;
            progressBar.Visible = true;
            dataGridView.DataSource = null;

            // 设置连接字符串并启动查询
            connectionString = BuildConnectionString();
            backgroundWorker.RunWorkerAsync();
        }

        private async void buttonTestLoad_ClickAsync(object sender, EventArgs e)
        {
            string code = textBoxTsCode.Text.Trim();
            if (string.IsNullOrEmpty(code))
            {
                MessageBox.Show("Please enter a stock code.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string tsCode = code.GetTsCode();
            await UpdateSelectedPlatesLabel(tsCode); // 新增调用

            lastTsCode = code;
            await LoadWebPagesForStock(code);
            await LoadPolarChartForStockAsync(code);
        }

        private string BuildConnectionString()
        {
            return $"Host={textBoxHost.Text};Port={textBoxPort.Text};Database={textBoxDatabase.Text};Username={textBoxUser.Text};Password={textBoxPassword.Text}";
        }

        #region Background work code
        private void InitializeBackgroundWork()
        {

            backgroundWorker = new BackgroundWorker();
            backgroundWorker.DoWork += BackgroundWorker_DoWork;
            backgroundWorker.RunWorkerCompleted += BackgroundWorker_RunWorkerCompleted;
        }

        private void BackgroundWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                string select = @"SELECT 
    t1.ts_code, 
    t2.name,
    t1.trade_date,
    t1.glue6_pct,
    t1.turnover_per_volatility_90, 
    t1.ma250, 
    t2.limit_up_days, 
    t3.pe_ttm,
    t2.industry_detail,
    t3.total_mv,
    t2.listed_days,
    t1.poc,
    t1.vwap,
    t4.close,
    COALESCE(t5.add_count, 0) AS add_count, 
    COALESCE(t5.minus_count, 0) AS minus_count";

                string fromJoin = @" FROM daily_key_tech_factors t1
    INNER JOIN daily_finances t2 ON t1.ts_code = t2.ts_code AND t2.trade_date = t1.trade_date
    INNER JOIN daily_fundamentals t3 ON t1.ts_code = t3.ts_code AND t3.trade_date = t1.trade_date
    INNER JOIN daily_hfq_kline_data t4 ON t1.ts_code = t4.ts_code AND t4.trade_date = t1.trade_date
    LEFT JOIN daily_foreign_holdings t5 ON t1.ts_code = t5.ts_code AND t5.trade_date = t1.trade_date";

                string where = @" WHERE t1.trade_date BETWEEN @start_date AND @end_date
    AND t2.name NOT LIKE '%ST%' 
    AND t1.ma250 IS NOT NULL 
    AND t1.ma250::TEXT != 'NaN'";

                var parameters = new List<NpgsqlParameter>
        {
            new NpgsqlParameter("@start_date", NpgsqlDbType.Date) { Value = dateTimePickerStart.Value.Date },
            new NpgsqlParameter("@end_date", NpgsqlDbType.Date) { Value = dateTimePickerEnd.Value.Date }
        };

                // 如果是加载缓存模式，添加 ts_code 过滤
                if (cacheCodes != null && cacheCodes.Count > 0)
                {
                    where += " AND t1.ts_code = ANY(@codes)";
                    parameters.Add(new NpgsqlParameter("@codes", NpgsqlDbType.Array | NpgsqlDbType.Varchar) { Value = cacheCodes.ToArray() });
                    cacheCodes = null; // 重置
                }

                // 根据板块ComboBox动态添加JOIN（交集过滤，单选）
                string[] plateTypes = { "industry", "concept", "style", "index", "region", "custom" };
                ComboBox[] plateCombos = { comboIndustry, comboConcept, comboStyle, comboIndex, comboRegion, comboCustom };
                int aliasIndex = 6; // 从t6开始

                for (int i = 0; i < plateTypes.Length; i++)
                {
                    string selectedPlate = plateCombos[i].Invoke(new Func<string>(() => plateCombos[i].SelectedItem?.ToString())) ?? "All";
                    if (selectedPlate != "All")
                    {
                        fromJoin += $" INNER JOIN stock_plate_mapping t{aliasIndex} ON t1.ts_code = t{aliasIndex}.ts_code AND t{aliasIndex}.plate_type = @plate_type_{i} AND t{aliasIndex}.plate_name = @plate_name_{i}";
                        parameters.Add(new NpgsqlParameter($"@plate_type_{i}", NpgsqlDbType.Text) { Value = plateTypes[i] });
                        parameters.Add(new NpgsqlParameter($"@plate_name_{i}", NpgsqlDbType.Text) { Value = selectedPlate });
                        aliasIndex++;
                    }
                }

                string currentLogic = "";
                int paramIndex = 1;
                foreach (DataGridViewRow row in conditionsDGV.Rows)
                {
                    if (row.IsNewRow || row.Cells["Table"].Value == null) continue;

                    string logicOp = (string)row.Cells["Logic"].Value;
                    if (!string.IsNullOrEmpty(logicOp))
                    {
                        where += $" {logicOp} ";
                        currentLogic = logicOp;
                    }

                    string tableName = (string)row.Cells["Table"].Value;
                    string alias = tableAliases[tableName];
                    string field = (string)row.Cells["Field"].Value;
                    string op = (string)row.Cells["Op"].Value;
                    string otherTable = (string)row.Cells["OtherTable"].Value;
                    string otherField = (string)row.Cells["OtherField"].Value;
                    string calcOp = (string)row.Cells["CalcOp"].Value;
                    string valStr = (string)row.Cells["Value"].Value;

                    if (string.IsNullOrEmpty(field) || string.IsNullOrEmpty(op)) continue;

                    string leftSide = $" {alias}.{field} ";
                    string rightSide = "";
                    bool isLike = op == "LIKE";
                    string cond = leftSide + op + " ";

                    if (!string.IsNullOrEmpty(otherTable) && !string.IsNullOrEmpty(otherField))
                    {
                        string otherAlias = tableAliases[otherTable];
                        rightSide = $" {otherAlias}.{otherField} ";

                        if (!string.IsNullOrEmpty(calcOp) && !string.IsNullOrEmpty(valStr) && !isLike)
                        {
                            string paramName = $"@p{paramIndex++}";
                            if (double.TryParse(valStr, out double val))
                            {
                                parameters.Add(new NpgsqlParameter(paramName, NpgsqlDbType.Double) { Value = val });
                                rightSide += $" {calcOp} {paramName} ";
                            }
                            else
                            {
                                continue;
                            }
                        }
                    }
                    else if (!string.IsNullOrEmpty(valStr))
                    {
                        string paramName = $"@p{paramIndex++}";
                        string type = fieldTypes[alias][field];

                        if (isLike)
                        {
                            if (type != "varchar") continue;
                            parameters.Add(new NpgsqlParameter(paramName, NpgsqlDbType.Text) { Value = valStr });
                            rightSide = paramName;
                        }
                        else
                        {
                            if (type == "numeric" || type == "int")
                            {
                                if (!double.TryParse(valStr, out double val)) continue;
                                parameters.Add(new NpgsqlParameter(paramName, NpgsqlDbType.Double) { Value = val });
                                rightSide = paramName;
                            }
                            else if (type == "varchar")
                            {
                                parameters.Add(new NpgsqlParameter(paramName, NpgsqlDbType.Text) { Value = valStr });
                                rightSide = paramName;
                            }
                            else
                            {
                                continue;
                            }
                        }
                    }
                    else
                    {
                        continue;
                    }

                    cond += rightSide;
                    where += cond;
                }

                string orderBy = " ORDER BY t1.turnover_per_volatility_90 DESC";

                string sql = select + fromJoin + where + orderBy;

                using var conn = new NpgsqlConnection(connectionString);
                conn.Open();
                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddRange(parameters.ToArray());

                using var reader = cmd.ExecuteReader();

                var dt = new DataTable();
                dt.Columns.Add("ts_code", typeof(string));
                dt.Columns.Add("name", typeof(string));
                dt.Columns.Add("trade_date", typeof(DateTime));
                dt.Columns.Add("glue6_pct", typeof(decimal));
                dt.Columns.Add("turnover_per_volatility_90", typeof(decimal));
                dt.Columns.Add("ma250", typeof(decimal));
                dt.Columns.Add("limit_up_days", typeof(int));
                dt.Columns.Add("pe_ttm", typeof(decimal));
                dt.Columns.Add("industry_detail", typeof(string));
                dt.Columns.Add("total_mv", typeof(decimal));
                dt.Columns.Add("listed_days", typeof(int));
                dt.Columns.Add("poc", typeof(decimal));
                dt.Columns.Add("vwap", typeof(decimal));
                dt.Columns.Add("close", typeof(decimal));
                dt.Columns.Add("add_count", typeof(int));
                dt.Columns.Add("minus_count", typeof(int));

                while (reader.Read())
                {
                    var row = dt.NewRow();
                    row["ts_code"] = reader.IsDBNull(0) ? DBNull.Value : reader.GetString(0);
                    row["name"] = reader.IsDBNull(1) ? DBNull.Value : reader.GetString(1);
                    row["trade_date"] = reader.IsDBNull(2) ? DBNull.Value : reader.GetDateTime(2);

                    try
                    {
                        row["glue6_pct"] = reader.IsDBNull(3) ? DBNull.Value : reader.GetDecimal(3);
                    }
                    catch (InvalidCastException)
                    {
                        row["glue6_pct"] = DBNull.Value;
                    }

                    try
                    {
                        row["turnover_per_volatility_90"] = reader.IsDBNull(4) ? DBNull.Value : reader.GetDecimal(4);
                    }
                    catch (InvalidCastException)
                    {
                        row["turnover_per_volatility_90"] = DBNull.Value;
                    }

                    try
                    {
                        row["ma250"] = reader.IsDBNull(5) ? DBNull.Value : reader.GetDecimal(5);
                    }
                    catch (InvalidCastException)
                    {
                        row["ma250"] = DBNull.Value;
                    }

                    row["limit_up_days"] = reader.IsDBNull(6) ? DBNull.Value : reader.GetInt32(6);

                    try
                    {
                        row["pe_ttm"] = reader.IsDBNull(7) ? DBNull.Value : reader.GetDecimal(7);
                    }
                    catch (InvalidCastException)
                    {
                        row["pe_ttm"] = DBNull.Value;
                    }

                    row["industry_detail"] = reader.IsDBNull(8) ? DBNull.Value : reader.GetString(8);

                    try
                    {
                        row["total_mv"] = reader.IsDBNull(9) ? DBNull.Value : reader.GetDecimal(9);
                    }
                    catch (InvalidCastException)
                    {
                        row["total_mv"] = DBNull.Value;
                    }
                    row["listed_days"] = reader.IsDBNull(10) ? DBNull.Value : reader.GetInt32(10);

                    try
                    {
                        row["poc"] = reader.IsDBNull(11) ? DBNull.Value : reader.GetDecimal(11);
                    }
                    catch (InvalidCastException)
                    {
                        row["poc"] = DBNull.Value;
                    }

                    try
                    {
                        row["vwap"] = reader.IsDBNull(12) ? DBNull.Value : reader.GetDecimal(12);
                    }
                    catch (InvalidCastException)
                    {
                        row["vwap"] = DBNull.Value;
                    }

                    try
                    {
                        row["close"] = reader.IsDBNull(13) ? DBNull.Value : reader.GetDecimal(13);
                    }
                    catch (InvalidCastException)
                    {
                        row["close"] = DBNull.Value;
                    }

                    row["add_count"] = reader.IsDBNull(14) ? DBNull.Value : reader.GetInt32(14);
                    row["minus_count"] = reader.IsDBNull(15) ? DBNull.Value : reader.GetInt32(15);

                    dt.Rows.Add(row);
                }

                e.Result = dt;
            }
            catch (Exception ex)
            {
                e.Result = ex;
            }
        }

        private void BackgroundWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            progressBar.Style = ProgressBarStyle.Blocks;
            progressBar.Value = 0;
            progressBar.Visible = false;

            if (e.Result is DataTable dt)
            {
                dataGridView.DataSource = dt;
                if (dt.Rows.Count > 0)
                {
                    //MessageBox.Show($"Query successful, returned {dt.Rows.Count} rows.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Query successful, but no data returned. The table may be empty or conditions are too strict.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                // 缓存当前 ts_code 列表
                //CacheTsCodes(dt);
            }
            else if (e.Result is Exception ex)
            {
                MessageBox.Show($"Query failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CacheTsCodes(DataTable dt)
        {
            
            try
            {
                List<string> codes = dt.Rows.Cast<DataRow>()
                    .Select(r => r["ts_code"]?.ToString())
                    .Where(code => !string.IsNullOrEmpty(code))
                    .Distinct()
                    .ToList();
                if (codes.Count > 0)
                {
                    string json = JsonSerializer.Serialize(codes, new JsonSerializerOptions { WriteIndented = true });
                    File.WriteAllText(CacheFilePath, json);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"缓存股票列表失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion


        private async void TabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lastTsCode)) return;
            var selectedTab = tabControl.SelectedTab;
            var webView = selectedTab.Controls.OfType<WebView2>().FirstOrDefault();
            if (webView != null)
            {
                string siteKey = selectedTab.Text;
                if (siteTemplates.TryGetValue(siteKey, out string? template))
                {
                    string url = template.Contains("tradingview") ? string.Format(template, lastTsCode.GetTradingViewCode()) : template.Contains("ranking9_3") ? string.Format(template, lastTsCode, lastTsCode.GetEmMarket()) : string.Format(template, lastTsCode);

                    await LoadWebView(webView, url);
                }
            }
        }

        private void textBoxTsCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                buttonTestLoad_ClickAsync(sender, e);
            }
        }



        #region PolarChart code
        private async Task<StockScore> GetStockDataAndScore(string tsCode, DateTime tradeDate)
        {
            try
            {
                connectionString = BuildConnectionString();

                string sql = @"SELECT 
                                t1.ts_code, 
                                t2.name,
                                t1.trade_date,
                                t1.glue6_pct, 
                                t1.turnover_per_volatility_90, 
                                t1.ma250,
                                t2.limit_up_days,
                                t3.pe_ttm,
                                t2.industry_detail,
                                t3.total_mv,
                                t2.listed_days,
                                t1.poc, 
                                t1.vwap, 
                                t4.close, 
                                COALESCE(t5.add_count, 0) AS add_count, 
                                COALESCE(t5.minus_count, 0) AS minus_count,
                                t1.volatility_90, 
                                t4.vol, 
                                t1.volume_30, 
                                t2.debt_ratio, 
                                t2.net_profit_ratio
                            FROM daily_key_tech_factors t1
                            INNER JOIN daily_finances t2 ON t1.ts_code = t2.ts_code AND t1.trade_date = t2.trade_date
                            INNER JOIN daily_fundamentals t3 ON t1.ts_code = t3.ts_code AND t1.trade_date = t3.trade_date
                            INNER JOIN daily_hfq_kline_data t4 ON t1.ts_code = t4.ts_code AND t1.trade_date = t4.trade_date
                            LEFT JOIN daily_foreign_holdings t5 ON t1.ts_code = t5.ts_code AND t1.trade_date = t5.trade_date
                            WHERE t1.ts_code = @ts_code AND t1.trade_date = @trade_date;";

                using var conn = new NpgsqlConnection(connectionString);
                await conn.OpenAsync();
                using var cmd = new NpgsqlCommand(sql, conn);

                var parameters = new List<NpgsqlParameter>
                {
                    new NpgsqlParameter("@ts_code", NpgsqlDbType.Text) { Value = tsCode.GetTsCode() },
                    new NpgsqlParameter("@trade_date", NpgsqlDbType.Date) { Value = tradeDate.Date }
                };
                cmd.Parameters.AddRange(parameters.ToArray());

                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    // 提取字段（处理 DBNull）
                    string dbTsCode = reader.IsDBNull(0) ? string.Empty : reader.GetString(0);
                    string name = reader.IsDBNull(1) ? string.Empty : reader.GetString(1);
                    DateTime dbTradeDate = reader.IsDBNull(2) ? DateTime.MinValue : reader.GetDateTime(2);
                    decimal glue6Pct = reader.IsDBNull(3) ? 0 : reader.GetDecimal(3);
                    decimal turnoverPerVolatility90 = reader.IsDBNull(4) ? 0 : reader.GetDecimal(4);
                    decimal ma250 = reader.IsDBNull(5) ? 0 : reader.GetDecimal(5);
                    int limitUpDays = reader.IsDBNull(6) ? 0 : reader.GetInt32(6);
                    decimal peTtm = -1;
                    try
                    {
                        peTtm = reader.IsDBNull(7) ? -1 : reader.GetDecimal(7);
                    }
                    catch (InvalidCastException)
                    {
                    }
                    string industryDetail = reader.IsDBNull(8) ? string.Empty : reader.GetString(8);
                    decimal totalMv = reader.IsDBNull(9) ? 0 : reader.GetDecimal(9);
                    int listedDays = reader.IsDBNull(10) ? 0 : reader.GetInt32(10);
                    decimal poc = reader.IsDBNull(11) ? 0 : reader.GetDecimal(11);
                    decimal vwap = reader.IsDBNull(12) ? 0 : reader.GetDecimal(12);
                    decimal close = reader.IsDBNull(13) ? 0 : reader.GetDecimal(13);
                    int addCount = reader.IsDBNull(14) ? 0 : reader.GetInt32(14);
                    int minusCount = reader.IsDBNull(15) ? 0 : reader.GetInt32(15);
                    decimal volatility90 = reader.IsDBNull(16) ? 0 : reader.GetDecimal(16);
                    decimal vol = reader.IsDBNull(17) ? 0 : reader.GetDecimal(17);
                    decimal volume30 = reader.IsDBNull(18) ? 0 : reader.GetDecimal(18);
                    decimal debtRatio = reader.IsDBNull(19) ? 50 : reader.GetDecimal(19);
                    decimal netProfitRatio = reader.IsDBNull(20) ? 0 : reader.GetDecimal(20);

                    // 计算分数
                    var evaluator = new StockEvaluator();
                    var score = new StockScore
                    {
                        FundamentalStability = evaluator.CalculateFundamentalStability(debtRatio, netProfitRatio, peTtm),
                        SectorPotential = evaluator.CalculateSectorPotential(addCount, minusCount, industryDetail, listedDays),
                        TechnicalExplosiveness = evaluator.CalculateTechnicalExplosiveness(glue6Pct, poc, vwap, close),
                        StockActivity = evaluator.CalculateStockActivity(turnoverPerVolatility90, limitUpDays, volatility90, vol, volume30)
                    };

                    // 更新 DataGridView
                    //await this.InvokeAsync(new Action(() =>
                    {
                        DataTable dt;
                        if (dataGridView.DataSource is DataTable existingDt)
                        {
                            dt = existingDt;
                        }
                        else
                        {
                            dt = new DataTable();
                            dt.Columns.Add("ts_code", typeof(string));
                            dt.Columns.Add("name", typeof(string));
                            dt.Columns.Add("trade_date", typeof(DateTime));
                            dt.Columns.Add("glue6_pct", typeof(decimal));
                            dt.Columns.Add("turnover_per_volatility_90", typeof(decimal));
                            dt.Columns.Add("ma250", typeof(decimal));
                            dt.Columns.Add("limit_up_days", typeof(int));
                            dt.Columns.Add("pe_ttm", typeof(decimal));
                            dt.Columns.Add("industry_detail", typeof(string));
                            dt.Columns.Add("total_mv", typeof(decimal));
                            dt.Columns.Add("listed_days", typeof(int));
                            dt.Columns.Add("poc", typeof(decimal));
                            dt.Columns.Add("vwap", typeof(decimal));
                            dt.Columns.Add("close", typeof(decimal));
                            dt.Columns.Add("add_count", typeof(int));
                            dt.Columns.Add("minus_count", typeof(int));
                            dataGridView.DataSource = dt;
                        }

                        // 检查是否已存在相同 ts_code 和 trade_date
                        bool exists = false;
                        foreach (DataRow row in dt.Rows)
                        {
                            var trade_date = (DateTime)row["trade_date"];
                            if (row["ts_code"]?.ToString() == dbTsCode &&
                                trade_date.ToString("yyyy-MM-dd") == dbTradeDate.ToString("yyyy-MM-dd"))
                            {
                                // 已存在：更新该行的数值字段（处理 NaN）
                                try { row["glue6_pct"] = glue6Pct; } catch { row["glue6_pct"] = DBNull.Value; }
                                try { row["turnover_per_volatility_90"] = turnoverPerVolatility90; } catch { row["turnover_per_volatility_90"] = DBNull.Value; }
                                try { row["ma250"] = ma250; } catch { row["ma250"] = DBNull.Value; }
                                row["limit_up_days"] = limitUpDays;
                                try { row["pe_ttm"] = peTtm == -1 ? DBNull.Value : peTtm; } catch { row["pe_ttm"] = DBNull.Value; }
                                row["industry_detail"] = industryDetail;
                                try { row["total_mv"] = totalMv; } catch { row["total_mv"] = DBNull.Value; }
                                row["listed_days"] = listedDays;
                                try { row["poc"] = poc; } catch { row["poc"] = DBNull.Value; }
                                try { row["vwap"] = vwap; } catch { row["vwap"] = DBNull.Value; }
                                try { row["close"] = close; } catch { row["close"] = DBNull.Value; }
                                row["add_count"] = addCount;
                                row["minus_count"] = minusCount;
                                exists = true;
                                break;
                            }
                        }

                        if (!exists)
                        {
                            // 不存在：插入新行
                            var newRow = dt.NewRow();
                            newRow["ts_code"] = dbTsCode;
                            newRow["name"] = name;
                            newRow["trade_date"] = dbTradeDate;
                            newRow["glue6_pct"] = glue6Pct;
                            newRow["turnover_per_volatility_90"] = turnoverPerVolatility90;
                            newRow["ma250"] = ma250;
                            newRow["limit_up_days"] = limitUpDays;
                            newRow["pe_ttm"] = peTtm;
                            newRow["industry_detail"] = industryDetail;
                            newRow["total_mv"] = totalMv;
                            newRow["listed_days"] = listedDays;
                            newRow["poc"] = poc;
                            newRow["vwap"] = vwap;
                            newRow["close"] = close;
                            newRow["add_count"] = addCount;
                            newRow["minus_count"] = minusCount;
                            dt.Rows.Add(newRow);
                        }

                        // 刷新 DataGridView 以显示更新
                        dataGridView.Refresh();

                        CacheTsCodes(dt);
                    }
                    ;//));

                    return score;
                }
                return new StockScore { /* 默认50 */ };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"get stock data and score exception {ex}");
                return new StockScore { /* 默认50 */ };
            }
        }



        private async Task LoadPolarChartForStockAsync(string tsCode)
        {
            // Update spider chart with fake data for testing
            var score = await GetStockDataAndScore(tsCode, dateTimePickerEnd.Value);
            UpdatePolarChart(tsCode, score);
        }
        private void InitializePolarChart()
        {
            // 初始化 PolarChart
            polarChart = new PolarChart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                TooltipTextPaint = new SolidColorPaint(SKColors.Black)
                {
                    SKTypeface = SKTypeface.FromFamilyName("Microsoft YaHei") // 提示框支持中文
                }
            };
            panel1.Controls.Add(polarChart);
            LiveCharts.Configure(config => config.AddSkiaSharp().AddDefaultMappers());

            // 初始化空图表，避免默认数字
            polarChart.Series = new ISeries[0];
            polarChart.AngleAxes = new PolarAxis[]
            {
                new PolarAxis
                {
                    Labels = new string[0],
                    IsVisible = false, // 隐藏初始标签
                    LabelsPaint = new SolidColorPaint(SKColors.Black)
                    {
                        SKTypeface = SKTypeface.FromFamilyName("Microsoft YaHei")
                    },
                    TextSize = 12
                }
            };
            polarChart.RadiusAxes = new PolarAxis[]
            {
                new PolarAxis
                {
                    MinLimit = 0,
                    MaxLimit = 100,
                    IsVisible = false, // 隐藏初始标签
                    LabelsPaint = new SolidColorPaint(SKColors.Gray)
                    {
                        SKTypeface = SKTypeface.FromFamilyName("Microsoft YaHei")
                    },
                    TextSize = 10
                }
            };
        }
        private void UpdatePolarChart(string tsCode, StockScore score)
        {
            string[] dimensions = {
                "基本面稳定性",
                "板块潜力",
                "形态爆发力",
                "股性活跃度"
            };

            double[] scores = score.ToArray();

            var series = new ISeries[]
            {
                new PolarLineSeries<double>
                {
                    Values = scores,
                    Stroke = new SolidColorPaint(SKColors.Blue) { StrokeThickness = 2 },
                    Fill = new SolidColorPaint(SKColors.Blue.WithAlpha(50)),
                    GeometrySize = 10,
                    LineSmoothness = 0,
                    Name = tsCode
                }
            };

            var angleAxes = new PolarAxis[]
            {
                new PolarAxis
                {
                    Labels = dimensions,
                    LabelsRotation = LiveCharts.TangentAngle,
                    LabelsBackground = LvcColor.Empty, // 修复为 LvcColor
                    LabelsPaint = new SolidColorPaint(SKColors.Black)
                    {
                        SKTypeface = SKTypeface.FromFamilyName("Microsoft YaHei")
                    },
                    TextSize = 12,
                    IsVisible = true // 显示定义的标签
                }
            };

            var radiusAxes = new PolarAxis[]
            {
                new PolarAxis
                {
                    MinLimit = 0,
                    MaxLimit = 100,
                    Labeler = value => value.ToString("N0"),
                    LabelsBackground = LvcColor.Empty, // 修复为 LvcColor
                    LabelsPaint = new SolidColorPaint(SKColors.Gray)
                    {
                        SKTypeface = SKTypeface.FromFamilyName("Microsoft YaHei")
                    },
                    TextSize = 10,
                    IsVisible = false // 显示半径轴标签
                }
            };

            polarChart.Series = series;
            polarChart.AngleAxes = angleAxes;
            polarChart.RadiusAxes = radiusAxes;
            polarChart.Title = new LabelVisual
            {
                Text = $"股票评分: {tsCode}",
                TextSize = 16,
                Paint = new SolidColorPaint(SKColors.Black)
                {
                    SKTypeface = SKTypeface.FromFamilyName("Microsoft YaHei")
                },
                Padding = new LiveChartsCore.Drawing.Padding(10)
            };
            polarChart.TooltipTextPaint = new SolidColorPaint(SKColors.Black)
            {
                SKTypeface = SKTypeface.FromFamilyName("Microsoft YaHei") // 提示框支持中文
            };

            polarChart.Invalidate();
        }
        #endregion

        #region WebView2 Code
        private async Task LoadWebPagesForStock(string tsCode)
        {
            var selectedTab = tabControl.SelectedTab;
            var webView = selectedTab.Controls.OfType<WebView2>().FirstOrDefault();
            if (webView != null)
            {
                string siteKey = selectedTab.Text;
                if (siteTemplates.TryGetValue(siteKey, out string template))
                {
                    string code = tsCode.GetTradingViewCode();
                    if (code == "unknown")
                    {
                        MessageBox.Show($"Stock code {tsCode} is not a valid code.", "Invalid Code", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    else if (code == "unsupported")
                    {
                        MessageBox.Show($"Stock code {tsCode} is not a valid code for TradingView.", "Invalid Code", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    string url = template.Contains("tradingview") ? string.Format(template, code) : template.Contains("ranking9_3") ? string.Format(template, tsCode, tsCode.GetEmMarket()) : string.Format(template, tsCode);
                    await LoadWebView(webView, url);
                }
            }
        }

        private async Task InitializeWebView2(WebView2 webView)
        {
            try
            {
                //lock (webViewLock)
                {
                    if (webView.CoreWebView2 == null)
                    {
                        if (!webView.IsHandleCreated)
                            webView.CreateControl();

                        await webView.EnsureCoreWebView2Async(sharedEnvironment);

                        webView.CoreWebView2.Settings.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36";
                        webView.CoreWebView2.Settings.IsScriptEnabled = true;
                        webView.CoreWebView2.Settings.IsWebMessageEnabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to initialize WebView2 ({webView.Name}): {ex.Message}", "WebView2 Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }

        private async Task LoadWebView(WebView2 webView, string url)
        {
            try
            {
                await InitializeWebView2(webView);
                if (webView.CoreWebView2 != null)
                {
                    webView.Source = new Uri(url);
                    webView.Invalidate();
                }
                else
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load web page: {ex.Message}", "WebView Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true });
            }
        }
        #endregion

        #region THS Hot Plate Code

        private void LoadPlateMappings()
        {
            try
            {
                string jsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "plate_mappings.json");
                if (File.Exists(jsonPath))
                {
                    string json = File.ReadAllText(jsonPath);
                    plateMapping = JsonSerializer.Deserialize<Dictionary<string, List<string>>>(json);
                }
                else
                {
                    plateMapping = new Dictionary<string, List<string>>();
                    MessageBox.Show("plate_mappings.json not found. Using empty mapping.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                plateMapping = new Dictionary<string, List<string>>();
                MessageBox.Show($"Failed to load plate_mappings.json: {ex.Message}. Using empty mapping.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void InitializeHotPlatesRefresh()
        {
            LoadPlateMappings(); // Load mappings from JSON
            // Configure hotPlatesDGV columns
            hotPlatesDGV.Columns.Clear();
            hotPlatesDGV.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = nameof(HotPlate.Name),
                    HeaderText = "Plate Name",
                    Name = nameof(HotPlate.Name),
                    DisplayIndex = 0,
                    Width = 150
                },
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = nameof(HotPlate.HotRankChg),
                    HeaderText = "Rank Change",
                    Name = nameof(HotPlate.HotRankChg),
                    DisplayIndex = 1,
                    Width = 80
                },
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = nameof(HotPlate.RiseAndFall),
                    HeaderText = "Rise/Fall",
                    Name = nameof(HotPlate.RiseAndFall),
                    DisplayIndex = 2,
                    Width = 80
                },
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = nameof(HotPlate.EtfName),
                    HeaderText = "ETF Name",
                    Name = nameof(HotPlate.EtfName),
                    DisplayIndex = 3,
                    Width = 120
                },
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = nameof(HotPlate.EtfRiseAndFall),
                    HeaderText = "ETF Rise/Fall",
                    Name = nameof(HotPlate.EtfRiseAndFall),
                    DisplayIndex = 4,
                    Width = 80
                },
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = nameof(HotPlate.Rate),
                    HeaderText = "Popularity",
                    Name = nameof(HotPlate.Rate),
                    DisplayIndex = 5,
                    Width = 100
                },
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = nameof(HotPlate.HotTag),
                    HeaderText = "Hot Tag",
                    Name = nameof(HotPlate.HotTag),
                    DisplayIndex = 6,
                    Width = 120
                },
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = nameof(HotPlate.Tag),
                    HeaderText = "Tag",
                    Name = nameof(HotPlate.Tag),
                    DisplayIndex = 7,
                    Width = 100
                },
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = nameof(HotPlate.Order),
                    HeaderText = "Order",
                    Name = nameof(HotPlate.Order),
                    DisplayIndex = 8,
                    Width = 60
                },
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = nameof(HotPlate.Type),
                    HeaderText = "Type",
                    Name = nameof(HotPlate.Type),
                    DisplayIndex = 9,
                    SortMode = DataGridViewColumnSortMode.Programmatic
                },
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = nameof(HotPlate.Code),
                    HeaderText = "Code",
                    Name = nameof(HotPlate.Code),
                    Visible = false
                },
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = nameof(HotPlate.MarketId),
                    HeaderText = "Market ID",
                    Name = nameof(HotPlate.MarketId),
                    Visible = false
                },
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = nameof(HotPlate.EtfMarketId),
                    HeaderText = "ETF Market ID",
                    Name = nameof(HotPlate.EtfMarketId),
                    Visible = false
                },
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = nameof(HotPlate.EtfProductId),
                    HeaderText = "ETF Product ID",
                    Name = nameof(HotPlate.EtfProductId),
                    Visible = false
                }
            });

            // Set default sort to Type ascending
            hotPlatesDGV.Sort(hotPlatesDGV.Columns[nameof(HotPlate.Type)], ListSortDirection.Ascending);

            refreshTimer = new System.Windows.Forms.Timer { Interval = 300000 }; // 5 minutes
            refreshTimer.Tick += async (s, e) => await RefreshHotPlatesAsync();
            refreshTimer.Start();

            // Initial load
            Task.Run(() => RefreshHotPlatesAsync());
        }

        private async Task RefreshHotPlatesAsync()
        {
            try
            {
                using var client = new HttpClient();
                client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");

                var conceptTask = client.GetStringAsync(conceptApiUrl);
                var industryTask = client.GetStringAsync(industryApiUrl);

                await Task.WhenAll(conceptTask, industryTask);

                var conceptJson = await conceptTask;
                var industryJson = await industryTask;

                var hotData = new List<HotPlate>();

                // Parse concept
                var conceptDoc = JsonDocument.Parse(conceptJson);
                if (conceptDoc.RootElement.GetProperty("status_code").GetInt32() == 0)
                {
                    var plateList = conceptDoc.RootElement.GetProperty("data").GetProperty("plate_list").EnumerateArray();
                    foreach (var plate in plateList)
                    {
                        hotData.Add(ParseHotPlate(plate, "概念"));
                    }
                }

                // Parse industry
                var industryDoc = JsonDocument.Parse(industryJson);
                if (industryDoc.RootElement.GetProperty("status_code").GetInt32() == 0)
                {
                    var plateList = industryDoc.RootElement.GetProperty("data").GetProperty("plate_list").EnumerateArray();
                    foreach (var plate in plateList)
                    {
                        hotData.Add(ParseHotPlate(plate, "行业"));
                    }
                }

                // Sort by Type ascending, then Rate descending
                hotData = hotData/*.OrderBy(h => h.Type)*/.OrderByDescending(h => double.TryParse(h.Rate, out double r) ? r : 0).Take(20 * 2).ToList();

                // Save to cache
                File.WriteAllText("hot_plates_cache.json", JsonSerializer.Serialize(hotData));

                // Update DGV on UI thread
                Invoke(new Action(() =>
                {
                    hotPlatesDGV.DataSource = hotData;
                    hotPlatesDGV.Refresh();
                }));
            }
            catch (Exception ex)
            {
                Invoke(new Action(() =>
                {
                    if (File.Exists("hot_plates_cache.json"))
                    {
                        var cachedJson = File.ReadAllText("hot_plates_cache.json");
                        var cachedData = JsonSerializer.Deserialize<List<HotPlate>>(cachedJson);
                        hotPlatesDGV.DataSource = cachedData.OrderBy(h => h.Type).ThenByDescending(h => double.TryParse(h.Rate, out double r) ? r : 0).Take(20).ToList();
                        hotPlatesDGV.Refresh();
                        MessageBox.Show($"API failed: {ex.Message}. Loaded cached data.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show($"Failed to refresh hot plates: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }));
            }
        }

        private HotPlate ParseHotPlate(JsonElement plate, string type)
        {
            var hotPlate = new HotPlate
            {
                Type = type,
                Code = plate.TryGetProperty("code", out var code) ? code.GetString() : null,
                RiseAndFall = plate.TryGetProperty("rise_and_fall", out var raf) && raf.ValueKind != JsonValueKind.Null && double.TryParse(raf.GetRawText(), out double rafVal) ? rafVal : null,
                EtfRiseAndFall = plate.TryGetProperty("etf_rise_and_fall", out var erf) && erf.ValueKind != JsonValueKind.Null && double.TryParse(erf.GetRawText(), out double erfVal) ? erfVal : null,
                HotRankChg = plate.TryGetProperty("hot_rank_chg", out var hrc) ? hrc.GetInt32() : 0,
                MarketId = plate.TryGetProperty("market_id", out var mid) ? mid.GetInt32() : 0,
                HotTag = plate.TryGetProperty("hot_tag", out var ht) ? ht.GetString() : null,
                EtfProductId = plate.TryGetProperty("etf_product_id", out var epi) ? epi.GetString() : null,
                Rate = plate.TryGetProperty("rate", out var rate) ? rate.GetString() : null,
                EtfName = plate.TryGetProperty("etf_name", out var en) ? en.GetString() : null,
                Name = plate.TryGetProperty("name", out var name) ? name.GetString() : null, // Clean name
                Tag = plate.TryGetProperty("tag", out var tag) ? tag.GetString() : null,
                EtfMarketId = plate.TryGetProperty("etf_market_id", out var emi) && emi.ValueKind != JsonValueKind.Null ? emi.GetInt32() : null,
                Order = plate.TryGetProperty("order", out var order) ? order.GetInt32() : 0
            };
            return hotPlate;
        }

        // Name cleaning function: remove parentheses and English abbreviations
        private string CleanPlateName(string name)
        {
            if (string.IsNullOrEmpty(name)) return name;
            // Remove content in parentheses, e.g., "(CPO)" or "(字节概念)"
            name = Regex.Replace(name, @"\(.*?\)", "").Trim();
            return name;
        }

        private void HotPlatesDGV_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var columnName = hotPlatesDGV.Columns[e.ColumnIndex].Name;
            var value = e.Value;

            if (columnName == nameof(HotPlate.HotRankChg) && value != null)
            {
                int rankChg = (int)value;
                e.Value = rankChg == 0 ? "-" : (rankChg > 0 ? $"+{rankChg}" : rankChg.ToString());
                e.FormattingApplied = true;
            }
            else if (columnName == nameof(HotPlate.RiseAndFall) && value != null)
            {
                e.Value = $"{value:F2}%";
                e.FormattingApplied = true;
            }
            else if (columnName == nameof(HotPlate.EtfRiseAndFall) && value != null)
            {
                e.Value = $"{value:F2}%";
                e.FormattingApplied = true;
            }
            else if (columnName == nameof(HotPlate.Rate) && value != null && double.TryParse(value.ToString(), out double rate))
            {
                e.Value = $"{(rate / 10000):F2}万热度";
                e.FormattingApplied = true;
            }
        }

        private void HotPlatesDGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = hotPlatesDGV.Rows[e.RowIndex];
            string type = row.Cells[nameof(HotPlate.Type)].Value?.ToString();
            string thsName = row.Cells[nameof(HotPlate.Name)].Value?.ToString();

            if (string.IsNullOrEmpty(type) || string.IsNullOrEmpty(thsName)) return;


            var tdxNames = comboConcept.Items.Cast<string>().Where(item => item != "All").ToList();
            tdxNames.AddRange(comboIndustry.Items.Cast<string>().Where(item => item != "All"));
            // Step 1: Check manual mapping
            List<string> mappedNames = null;
            if (plateMapping.TryGetValue(thsName, out var mappings))
            {
                mappedNames = mappings.Where(tdxNames.Contains).ToList(); // Filter valid ones
            }

            string selectedName = null;
            if (mappedNames != null && mappedNames.Count > 0)
            {
                if (mappedNames.Count == 1)
                {
                    selectedName = mappedNames[0];
                }
                else
                {
                    // Show selection dialog for 1-to-many
                    using (var form = new Form { Text = "Select Plate", Size = new Size(300, 200) })
                    {
                        var listBox = new ListBox { Dock = DockStyle.Fill, DataSource = mappedNames };
                        var btnOk = new Button { Text = "OK", Dock = DockStyle.Bottom };
                        btnOk.Click += (s, ev) => { form.DialogResult = DialogResult.OK; };
                        form.Controls.Add(listBox);
                        form.Controls.Add(btnOk);
                        if (form.ShowDialog() == DialogResult.OK && listBox.SelectedItem != null)
                        {
                            selectedName = listBox.SelectedItem.ToString();
                        }
                    }
                }
            }
            else
            {
                // Step 2: Exact match
                if (tdxNames.Contains(thsName))
                {
                    selectedName = thsName;
                }
                else
                {
                    // Step 3: Fuzzy match
                    selectedName = FindBestMatch(thsName, tdxNames);
                }
            }

            if (string.IsNullOrEmpty(selectedName))
            {
                MessageBox.Show($"The plate '{thsName}' has no mapping in the client.", "No Mapping", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Clear others
            var combos = new[] { comboIndustry, comboConcept, comboStyle, comboIndex, comboRegion, comboCustom };

            ComboBox targetCombo = comboConcept.Items.Contains(selectedName) ? comboConcept : comboIndustry;
            foreach (var combo in combos)
            {
                if (combo != targetCombo)
                {
                    combo.SelectedItem = "All";
                }
            }
            conditionsDGV.Rows.Clear();

            // Set and load
            targetCombo.SelectedItem = selectedName;
            buttonLoadData.PerformClick();
        }

        private int LevenshteinDistance(string s1, string s2)
        {
            if (s1.Length < s2.Length)
                return LevenshteinDistance(s2, s1);

            if (s2.Length == 0)
                return s1.Length;

            int[] previousRow = Enumerable.Range(0, s2.Length + 1).ToArray();
            for (int i = 0; i < s1.Length; i++)
            {
                int[] currentRow = new int[s2.Length + 1];
                currentRow[0] = i + 1;
                for (int j = 0; j < s2.Length; j++)
                {
                    int insertions = previousRow[j + 1] + 1;
                    int deletions = currentRow[j] + 1;
                    int substitutions = previousRow[j] + (s1[i] != s2[j] ? 1 : 0);
                    currentRow[j + 1] = Math.Min(Math.Min(insertions, deletions), substitutions);
                }
                previousRow = currentRow;
            }
            return previousRow[s2.Length];
        }

        private string FindBestMatch(string thsName, List<string> tdxNames)
        {
            string bestMatch = null;
            double maxSimilarity = 0;

            foreach (var tdxName in tdxNames)
            {
                int dist = LevenshteinDistance(thsName, tdxName);
                double similarity = 1.0 - (double)dist / Math.Max(thsName.Length, tdxName.Length);

                if (similarity > maxSimilarity)
                {
                    maxSimilarity = similarity;
                    bestMatch = tdxName;
                }
            }

            return maxSimilarity >= 0.5 ? bestMatch : null; // Threshold 0.5 (50%)
        }

        private void HotPlatesDGV_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = hotPlatesDGV.Rows[e.RowIndex];
            string type = row.Cells[nameof(HotPlate.Type)].Value?.ToString();
            if (type == "概念")
            {
                row.DefaultCellStyle.BackColor = Color.LightBlue;
            }
            else if (type == "行业")
            {
                row.DefaultCellStyle.BackColor = Color.LightGreen;
            }
        }

        private void buttonRefreshHotPlates_Click(object sender, EventArgs e)
        {
            Task.Run(() => RefreshHotPlatesAsync());
        }

        #endregion
    }


}