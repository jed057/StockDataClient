using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Npgsql;
using NpgsqlTypes;

namespace AStockDataClient
{
    public partial class Form1 : Form
    {
        private BackgroundWorker backgroundWorker;
        private string connectionString;
        private string lastTsCode; // 存储最后选择的股票代码
        private CoreWebView2Environment sharedEnvironment; // 单一共享环境
        private readonly object webViewLock = new object(); // 同步锁

        // 表别名
        private Dictionary<string, string> tableAliases = new Dictionary<string, string>
        {
            { "daily_key_tech_factors", "t1" },
            { "daily_finances", "t2" },
            { "daily_fundamentals", "t3" },
            { "daily_hfq_kline_data", "t4" },
            { "daily_foreign_holdings", "t5" }
        };

        // 字段类型：别名 -> 字段 -> 类型 ("numeric", "int", "varchar")
        private Dictionary<string, Dictionary<string, string>> fieldTypes = new Dictionary<string, Dictionary<string, string>>
        {
            {
                "t1", new Dictionary<string, string>
                {
                    { "glue5_pct", "numeric" }, { "glue6_pct", "numeric" }, { "ma5", "numeric" }, { "ma10", "numeric" },
                    { "ma30", "numeric" }, { "ma60", "numeric" }, { "ma120", "numeric" }, { "ma250", "numeric" },
                    { "volume_5", "numeric" }, { "volume_30", "numeric" }, { "turnover_90", "numeric" },
                    { "daily_volatility", "numeric" }, { "volatility_90", "numeric" }, { "turnover_per_volatility_90", "numeric" },
                    { "hh", "numeric" }, { "ll", "numeric" }, { "h1b", "numeric" }, { "l1b", "numeric" },
                    { "h2b", "numeric" }, { "l2b", "numeric" }, { "h3b", "numeric" }, { "l3b", "numeric" },
                    { "vah", "numeric" }, { "val", "numeric" }, { "poc", "numeric" }, { "vwap", "numeric" },
                    { "vwap_u1", "numeric" }, { "vwap_l1", "numeric" }
                }
            },
            {
                "t2", new Dictionary<string, string>
                {
                    { "debt_ratio", "numeric" }, { "holder_num", "numeric" }, { "cash", "numeric" },
                    { "cashflow_oper", "numeric" }, { "net_profit", "numeric" }, { "limit_up_days", "int" },
                    { "net_profit_ratio", "numeric" }, { "industry_detail", "varchar" }, { "region", "varchar" },
                    { "listed_days", "int" }, { "name", "varchar" }
                }
            },
            {
                "t3", new Dictionary<string, string>
                {
                    { "pe_ttm", "numeric" }, { "pb", "numeric" }, { "turnover_rate", "numeric" },
                    { "total_share", "numeric" }, { "total_mv", "numeric" }
                }
            },
            {
                "t4", new Dictionary<string, string>
                {
                    { "open", "numeric" }, { "high", "numeric" }, { "low", "numeric" },
                    { "close", "numeric" }, { "vol", "numeric" }, { "amount", "numeric" }
                }
            },
            {
                "t5", new Dictionary<string, string>
                {
                    { "add_count", "int" }, { "minus_count", "int" }
                }
            }
        };

        // 表名列表用于下拉框
        private List<string> tableNames = new List<string>
        {
            "daily_key_tech_factors", "daily_finances", "daily_fundamentals",
            "daily_hfq_kline_data", "daily_foreign_holdings"
        };

        // 网站 URL 模板
        private Dictionary<string, string> siteTemplates = new Dictionary<string, string>
        {
            { "TradingView", "https://cn.tradingview.com/chart/VSnIcA0a/?symbol={0}" },
            { "TDX", "http://page3.tdx.com.cn:7615/site/pcwebcall_static/bxb/bxb.html?code={0}&color=0" },
            { "THS F10", "https://basic.10jqka.com.cn/{0}/" },
            { "WenCai","https://www.iwencai.com/unifiedwap/result?typed=1&preParams=&ts=1&f=1&qs=f10stock_query&selfsectsn=&querytype=&searchfilter=&tid=stockpick&w={0}"},
            { "SaoLei","https://www.iwencai.com/unifiedwap/result?ts=1&f=1&qs=ops_ths_data&tid=stockpick&w={0}%E6%89%AB%E9%9B%B7"} };

        // 代理设置
        private const string ProxyAddress = "http://127.0.0.1:7890"; // 替换为你的实际代理地址
        // 如果需要代理认证，取消注释并设置
        // private const string ProxyUsername = "your_username";
        // private const string ProxyPassword = "your_password";

        // 条件序列化类
        public class Condition
        {
            public string Logic { get; set; } = "";
            public string Table { get; set; } = "";
            public string Field { get; set; } = "";
            public string Op { get; set; } = "";
            public string Value { get; set; } = "";
        }

        public Form1()
        {
            InitializeComponent();
            backgroundWorker = new BackgroundWorker();
            backgroundWorker.DoWork += BackgroundWorker_DoWork;
            backgroundWorker.RunWorkerCompleted += BackgroundWorker_RunWorkerCompleted;
            this.WindowState = FormWindowState.Maximized;

            // DataGridView 设置
            dataGridView.RowHeadersVisible = false;
            dataGridView.ReadOnly = true;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.AllowUserToAddRows = false;
            dataGridView.SelectionChanged += DataGridView_SelectionChanged;

            // Conditions DGV 设置
            var logicCol = new DataGridViewComboBoxColumn
            {
                Name = "Logic",
                HeaderText = "逻辑运算符",
                DataSource = new string[] { "", "AND", "OR" },
                FlatStyle = FlatStyle.Flat,
                Width = 100
            };
            var tableCol = new DataGridViewComboBoxColumn
            {
                Name = "Table",
                HeaderText = "表",
                DataSource = tableNames,
                FlatStyle = FlatStyle.Flat,
                Width = 200
            };
            var fieldCol = new DataGridViewComboBoxColumn
            {
                Name = "Field",
                HeaderText = "字段",
                FlatStyle = FlatStyle.Flat,
                Width = 200
            };
            var opCol = new DataGridViewComboBoxColumn
            {
                Name = "Op",
                HeaderText = "运算符",
                DataSource = new string[] { ">", "<", ">=", "<=", "=", "LIKE" },
                FlatStyle = FlatStyle.Flat,
                Width = 100
            };
            var valueCol = new DataGridViewTextBoxColumn
            {
                Name = "Value",
                HeaderText = "值",
                Width = 150
            };

            conditionsDGV.Columns.Add(logicCol);
            conditionsDGV.Columns.Add(tableCol);
            conditionsDGV.Columns.Add(fieldCol);
            conditionsDGV.Columns.Add(opCol);
            conditionsDGV.Columns.Add(valueCol);

            conditionsDGV.RowHeadersVisible = false;
            conditionsDGV.CellValueChanged += ConditionsDGV_CellValueChanged;
            conditionsDGV.AllowUserToAddRows = false;

            // 默认日期
            dateTimePickerStart.Value = new DateTime(2025, 9, 8);
            dateTimePickerEnd.Value = new DateTime(2025, 9, 8);

            // 格式化日期选择器
            dateTimePickerStart.Format = DateTimePickerFormat.Custom;
            dateTimePickerStart.CustomFormat = "yyyy-MM-dd";
            dateTimePickerEnd.Format = DateTimePickerFormat.Custom;
            dateTimePickerEnd.CustomFormat = "yyyy-MM-dd";

            // TabControl 事件
            tabControl.SelectedIndexChanged += TabControl_SelectedIndexChanged;
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            // 检查 WebView2 Runtime 是否可用
            try
            {
                string webView2Version = CoreWebView2Environment.GetAvailableBrowserVersionString();
                if (string.IsNullOrEmpty(webView2Version))
                {
                    MessageBox.Show("未检测到 Microsoft Edge WebView2 Runtime。请从 https://developer.microsoft.com/en-us/microsoft-edge/webview2/ 安装。网页将使用默认浏览器打开。", "WebView2 Runtime 缺失", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    Console.WriteLine($"WebView2 Runtime 版本: {webView2Version}");
                    // 创建单一共享环境（不设置代理）
                    sharedEnvironment = await CoreWebView2Environment.CreateAsync();
                    Console.WriteLine("共享 WebView2 环境创建成功");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"检查 WebView2 Runtime 失败：{ex.Message}。网页将使用默认浏览器打开。", "初始化错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Console.WriteLine($"检查 WebView2 Runtime 异常: {ex}");
            }
        }

        private async Task InitializeWebView2(WebView2 webView, bool useProxy)
        {
            //lock (webViewLock) // 同步锁避免并发初始化
            {
                try
                {
                    if (webView.CoreWebView2 == null)
                    {
                        Console.WriteLine($"初始化 WebView2 ({webView.Name}), 使用代理: {useProxy}");
                        // 确保控件已加载到窗体
                        if (!webView.IsHandleCreated)
                        {
                            webView.CreateControl();
                            Console.WriteLine($"为 {webView.Name} 创建控件句柄");
                        }

                        await webView.EnsureCoreWebView2Async(sharedEnvironment);
                        Console.WriteLine($"WebView2 ({webView.Name}) 初始化成功");

                        // 清理缓存
                        //await webView.CoreWebView2.Profile.ClearBrowsingDataAsync();
                        //Console.WriteLine($"WebView2 ({webView.Name}) 缓存已清理");

                        // 设置 UserAgent
                        webView.CoreWebView2.Settings.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36 Edg/120.0.0.0";
                        webView.CoreWebView2.Settings.IsScriptEnabled = true;
                        webView.CoreWebView2.Settings.IsWebMessageEnabled = true;
                        //webView.CoreWebView2.NavigationTimeout = 120000; // 设置 120 秒超时
                        Console.WriteLine($"为 {webView.Name} 设置导航超时 120 秒");

                        // 动态代理设置
                        if (useProxy && webView == webViewTradingView)
                        {
                            webView.CoreWebView2.AddWebResourceRequestedFilter("*", CoreWebView2WebResourceContext.All);
                            webView.CoreWebView2.WebResourceRequested += (s, args) =>
                            {
                                if (args.Request.Uri.Contains("tradingview.com"))
                                {
                                    // 代理通过环境变量设置，避免请求头问题
                                    Environment.SetEnvironmentVariable("HTTP_PROXY", ProxyAddress);
                                    Environment.SetEnvironmentVariable("HTTPS_PROXY", ProxyAddress);
                                    Console.WriteLine($"为 {args.Request.Uri} 设置代理环境变量: {ProxyAddress}");
                                    // 如果需要代理认证，取消注释
                                    /*
                                    string auth = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{ProxyUsername}:{ProxyPassword}"));
                                    args.Request.Headers.SetHeader("Proxy-Authorization", $"Basic {auth}");
                                    Console.WriteLine($"为 {args.Request.Uri} 设置代理认证");
                                    */
                                }
                            };
                        }

                        // 导航事件
                        /*webView.CoreWebView2.NavigationStarting += (s, args) =>
                        {
                            Console.WriteLine($"导航开始 ({webView.Name}): {args.Uri}");
                        };
                        webView.CoreWebView2.NavigationCompleted += (s, args) =>
                        {
                            Console.WriteLine($"导航完成 ({webView.Name}): 成功={args.IsSuccess}, 错误={args.WebErrorStatus}, URL={webView.Source}");
                            if (!args.IsSuccess)
                            {
                                MessageBox.Show($"页面加载失败 ({webView.Name})：{args.WebErrorStatus}", "加载错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            // 强制重绘
                            webView.Invalidate();
                        };*/

                        // 启用开发者工具（调试用）
                        // webView.CoreWebView2.OpenDevToolsWindow();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"初始化 WebView2 ({webView.Name}) 失败：{ex.Message}。相关页面将使用默认浏览器打开。", "初始化错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Console.WriteLine($"WebView2 ({webView.Name}) 初始化异常: {ex}");
                    throw;
                }
            }
        }

        private void ConditionsDGV_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == conditionsDGV.Columns["Table"].Index && e.RowIndex >= 0)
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
                foreach (DataGridViewRow row in conditionsDGV.SelectedRows.Cast<DataGridViewRow>().ToList())
                {
                    conditionsDGV.Rows.Remove(row);
                }
            }
        }

        private void buttonSaveConditions_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "JSON 文件 (*.json)|*.json",
                Title = "保存条件"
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
                            Value = row.Cells["Value"].Value?.ToString() ?? ""
                        });
                    }
                }

                string json = JsonSerializer.Serialize(conditions, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(saveDialog.FileName, json);
                MessageBox.Show("条件保存成功！", "保存", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void buttonLoadConditions_Click(object sender, EventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog
            {
                Filter = "JSON 文件 (*.json)|*.json",
                Title = "加载条件"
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
                    }
                    MessageBox.Show("条件加载成功！", "加载", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"加载失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonTestConnection_Click(object sender, EventArgs e)
        {
            try
            {
                string connStr = BuildConnectionString();
                using var conn = new NpgsqlConnection(connStr);
                conn.Open();
                MessageBox.Show("连接成功！", "测试", MessageBoxButtons.OK, MessageBoxIcon.Information);

                using var cmd = new NpgsqlCommand("SELECT MAX(trade_date) FROM daily_key_tech_factors", conn);
                var maxDateObj = cmd.ExecuteScalar();
                if (maxDateObj != null && maxDateObj != DBNull.Value)
                {
                    DateTime maxDate = (DateTime)maxDateObj;
                    dateTimePickerStart.Value = maxDate;
                    dateTimePickerEnd.Value = maxDate;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"连接失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonLoadData_Click(object sender, EventArgs e)
        {
            if (backgroundWorker.IsBusy) return;

            progressBar.Style = ProgressBarStyle.Marquee;
            progressBar.Visible = true;
            dataGridView.DataSource = null;

            connectionString = BuildConnectionString();
            backgroundWorker.RunWorkerAsync();
        }

        private void buttonTestLoad_Click(object sender, EventArgs e)
        {
            string tsCode = textBoxTsCode.Text.Trim();
            if (string.IsNullOrEmpty(tsCode))
            {
                MessageBox.Show("请输入股票代码。", "输入错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lastTsCode = tsCode;
            LoadWebPagesForStock(tsCode);
        }

        private string BuildConnectionString()
        {
            return $"Host={textBoxHost.Text};Port={textBoxPort.Text};Database={textBoxDatabase.Text};Username={textBoxUser.Text};Password={textBoxPassword.Text}";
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
                    t2.listed_days,
                    t1.poc,
                    t1.vwap,
                    t4.close,
                    t5.add_count,
                    t5.minus_count";

                string fromJoin = @" FROM daily_key_tech_factors t1
                    INNER JOIN daily_finances t2 ON t1.ts_code = t2.ts_code
                    INNER JOIN daily_fundamentals t3 ON t1.ts_code = t3.ts_code
                    INNER JOIN daily_hfq_kline_data t4 ON t1.ts_code = t4.ts_code
                    INNER JOIN daily_foreign_holdings t5 ON t1.ts_code = t5.ts_code";

                string where = @" WHERE t1.trade_date BETWEEN @start_date AND @end_date
                    AND t3.trade_date = t1.trade_date AND t2.trade_date = t1.trade_date AND t4.trade_date = t1.trade_date AND t5.trade_date = t1.trade_date
                    AND t1.ma250 IS NOT NULL AND t1.ma250::TEXT != 'NaN'";

                var parameters = new List<NpgsqlParameter>
                {
                    new NpgsqlParameter("@start_date", NpgsqlDbType.Date) { Value = dateTimePickerStart.Value.Date },
                    new NpgsqlParameter("@end_date", NpgsqlDbType.Date) { Value = dateTimePickerEnd.Value.Date }
                };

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
                    string valStr = (string)row.Cells["Value"].Value;

                    if (string.IsNullOrEmpty(field) || string.IsNullOrEmpty(op) || string.IsNullOrEmpty(valStr)) continue;

                    string type = fieldTypes[alias][field];
                    string paramName = $"@p{paramIndex++}";
                    string cond = $" {alias}.{field} {op} ";

                    if (op == "LIKE")
                    {
                        if (type != "varchar")
                        {
                            continue;
                        }
                        parameters.Add(new NpgsqlParameter(paramName, NpgsqlDbType.Text) { Value = valStr });
                        cond += paramName;
                    }
                    else
                    {
                        if (type == "numeric" || type == "int")
                        {
                            double val = double.Parse(valStr);
                            parameters.Add(new NpgsqlParameter(paramName, NpgsqlDbType.Double) { Value = val });
                            cond += paramName;
                        }
                        else if (type == "varchar")
                        {
                            parameters.Add(new NpgsqlParameter(paramName, NpgsqlDbType.Text) { Value = valStr });
                            cond += paramName;
                        }
                    }

                    where += cond;
                }

                string orderBy = " ORDER BY t1.turnover_per_volatility_90 DESC";

                string sql = select + fromJoin + where + orderBy;

                using var conn = new NpgsqlConnection(connectionString);
                conn.Open();
                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddRange(parameters.ToArray());
                using var adapter = new NpgsqlDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);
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
                    MessageBox.Show($"查询成功，返回 {dt.Rows.Count} 行数据。", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("查询成功，但未返回数据。表可能为空或条件过于严格。", "无数据", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else if (e.Result is Exception ex)
            {
                MessageBox.Show($"查询失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void DataGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count == 0) return;
            string tsCode = dataGridView.SelectedRows[0].Cells["ts_code"].Value?.ToString();
            if (string.IsNullOrEmpty(tsCode)) return;

            lastTsCode = tsCode;
            await LoadWebPagesForStock(tsCode);
        }

        private async void TabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lastTsCode)) return;
            var selectedTab = tabControl.SelectedTab;
            var webView = selectedTab.Controls.OfType<WebView2>().FirstOrDefault();
            if (webView != null)
            {
                string siteKey = selectedTab.Text;
                if (siteTemplates.TryGetValue(siteKey, out string template))
                {
                    string code = lastTsCode.Contains(".") ? lastTsCode.Split('.')[0] : lastTsCode;
                    string exchange = lastTsCode.EndsWith(".SH") ? "SSE" : lastTsCode.EndsWith(".SZ") ? "SZSE" : "SSE";
                    string url = siteKey == "TradingView" ? string.Format(template, exchange + "%3A" + code) : string.Format(template, code);
                    await LoadWebView(webView, url, siteKey == "TradingView");
                }
            }
        }

        private async Task LoadWebPagesForStock(string tsCode)
        {
            var selectedTab = tabControl.SelectedTab;
            var webView = selectedTab.Controls.OfType<WebView2>().FirstOrDefault();
            if (webView != null)
            {
                string siteKey = selectedTab.Text;
                if (siteTemplates.TryGetValue(siteKey, out string template))
                {
                    string code = tsCode.Contains(".") ? tsCode.Split('.')[0] : tsCode;
                    string exchange = tsCode.EndsWith(".SH") ? "SSE" : tsCode.EndsWith(".SZ") ? "SZSE" : "SSE";
                    string url = siteKey == "TradingView" ? string.Format(template, exchange + "%3A" + code) : string.Format(template, code);
                    await LoadWebView(webView, url, siteKey == "TradingView");
                }
            }
        }

        private async Task LoadWebView(WebView2 webView, string url, bool useProxy)
        {
            try
            {
                await InitializeWebView2(webView, useProxy);
                if (webView.CoreWebView2 != null)
                {
                    Console.WriteLine($"加载 URL ({webView.Name}): {url}");
                    webView.Source = new Uri(url);
                    webView.Invalidate(); // 强制重绘
                }
                else
                {
                    MessageBox.Show($"WebView2 ({webView.Name}) 未初始化，打开 {url} 到默认浏览器。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载页面失败 ({webView.Name})：{ex.Message}。打开 {url} 到默认浏览器。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Console.WriteLine($"加载页面异常 ({webView.Name}): {ex}");
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true });
            }
        }
    }
}