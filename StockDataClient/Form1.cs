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
        private string lastTsCode; // Store the last selected stock code
        private CoreWebView2Environment sharedEnvironment; // Single shared environment
        private readonly object webViewLock = new object(); // Synchronization lock

        // Table aliases
        private Dictionary<string, string> tableAliases = new Dictionary<string, string>
        {
            { "daily_key_tech_factors", "t1" },
            { "daily_finances", "t2" },
            { "daily_fundamentals", "t3" },
            { "daily_hfq_kline_data", "t4" },
            { "daily_foreign_holdings", "t5" }
        };

        // Field types: alias -> field -> type ("numeric", "int", "varchar")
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

        // Table name list for dropdown
        private List<string> tableNames = new List<string>
        {
            "daily_key_tech_factors", "daily_finances", "daily_fundamentals",
            "daily_hfq_kline_data", "daily_foreign_holdings"
        };

        // Website URL templates
        private Dictionary<string, string> siteTemplates = new Dictionary<string, string>
        {
            { "TradingView", "https://cn.tradingview.com/chart/VSnIcA0a/?symbol={0}" },
            { "TDX", "http://page3.tdx.com.cn:7615/site/pcwebcall_static/bxb/bxb.html?code={0}&color=0" },
            { "THS F10", "https://basic.10jqka.com.cn/{0}/" },
            { "WenCai", "https://www.iwencai.com/unifiedwap/result?typed=1&preParams=&ts=1&f=1&qs=f10stock_query&selfsectsn=&querytype=&searchfilter=&tid=stockpick&w={0}" },
            { "SaoLei", "https://www.iwencai.com/unifiedwap/result?ts=1&f=1&qs=ops_ths_data&tid=stockpick&w={0}%E6%89%AB%E9%9B%B7" }
        };

        // Proxy settings
        private const string ProxyAddress = "http://127.0.0.1:7890"; // Replace with your actual proxy address
        // If proxy authentication is needed, uncomment and set
        // private const string ProxyUsername = "your_username";
        // private const string ProxyPassword = "your_password";

        // Condition serialization class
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

            // DataGridView settings
            dataGridView.RowHeadersVisible = false;
            dataGridView.ReadOnly = true;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.AllowUserToAddRows = false;
            dataGridView.SelectionChanged += DataGridView_SelectionChanged;

            // Conditions DGV settings
            var logicCol = new DataGridViewComboBoxColumn
            {
                Name = "Logic",
                HeaderText = "Logical Operator",
                DataSource = new string[] { "", "AND", "OR" },
                FlatStyle = FlatStyle.Flat,
                Width = 100
            };
            var tableCol = new DataGridViewComboBoxColumn
            {
                Name = "Table",
                HeaderText = "Table",
                DataSource = tableNames,
                FlatStyle = FlatStyle.Flat,
                Width = 200
            };
            var fieldCol = new DataGridViewComboBoxColumn
            {
                Name = "Field",
                HeaderText = "Field",
                FlatStyle = FlatStyle.Flat,
                Width = 200
            };
            var opCol = new DataGridViewComboBoxColumn
            {
                Name = "Op",
                HeaderText = "Operator",
                DataSource = new string[] { ">", "<", ">=", "<=", "=", "LIKE" },
                FlatStyle = FlatStyle.Flat,
                Width = 100
            };
            var valueCol = new DataGridViewTextBoxColumn
            {
                Name = "Value",
                HeaderText = "Value",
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

            // Default dates
            dateTimePickerStart.Value = new DateTime(2025, 9, 8);
            dateTimePickerEnd.Value = new DateTime(2025, 9, 8);

            // Format date pickers
            dateTimePickerStart.Format = DateTimePickerFormat.Custom;
            dateTimePickerStart.CustomFormat = "yyyy-MM-dd";
            dateTimePickerEnd.Format = DateTimePickerFormat.Custom;
            dateTimePickerEnd.CustomFormat = "yyyy-MM-dd";

            // TabControl event
            tabControl.SelectedIndexChanged += TabControl_SelectedIndexChanged;
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            // Check if WebView2 Runtime is available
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
                    // Create a single shared environment (no proxy set)
                    sharedEnvironment = await CoreWebView2Environment.CreateAsync();
                    Console.WriteLine("Shared WebView2 environment created successfully");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to check WebView2 Runtime: {ex.Message}. Pages will open in the default browser.", "Initialization Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Console.WriteLine($"WebView2 Runtime check exception: {ex}");
            }
        }

        private async Task InitializeWebView2(WebView2 webView, bool useProxy)
        {
            //lock (webViewLock) // Synchronization lock to avoid concurrent initialization
            {
                try
                {
                    if (webView.CoreWebView2 == null)
                    {
                        Console.WriteLine($"Initializing WebView2 ({webView.Name}), using proxy: {useProxy}");
                        // Ensure the control is loaded to the form
                        if (!webView.IsHandleCreated)
                        {
                            webView.CreateControl();
                            Console.WriteLine($"Created control handle for {webView.Name}");
                        }

                        await webView.EnsureCoreWebView2Async(sharedEnvironment);
                        Console.WriteLine($"WebView2 ({webView.Name}) initialized successfully");

                        // Clear cache
                        //await webView.CoreWebView2.Profile.ClearBrowsingDataAsync();
                        //Console.WriteLine($"WebView2 ({webView.Name}) cache cleared");

                        // Set UserAgent
                        webView.CoreWebView2.Settings.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36 Edg/120.0.0.0";
                        webView.CoreWebView2.Settings.IsScriptEnabled = true;
                        webView.CoreWebView2.Settings.IsWebMessageEnabled = true;
                        //webView.CoreWebView2.NavigationTimeout = 120000; // Set 120-second timeout
                        Console.WriteLine($"Set navigation timeout for {webView.Name} to 120 seconds");

                        // Dynamic proxy settings
                        if (useProxy && webView == webViewTradingView)
                        {
                            webView.CoreWebView2.AddWebResourceRequestedFilter("*", CoreWebView2WebResourceContext.All);
                            webView.CoreWebView2.WebResourceRequested += (s, args) =>
                            {
                                if (args.Request.Uri.Contains("tradingview.com"))
                                {
                                    // Set proxy via environment variables to avoid request header issues
                                    Environment.SetEnvironmentVariable("HTTP_PROXY", ProxyAddress);
                                    Environment.SetEnvironmentVariable("HTTPS_PROXY", ProxyAddress);
                                    Console.WriteLine($"Set proxy environment variable for {args.Request.Uri}: {ProxyAddress}");
                                    // If proxy authentication is needed, uncomment
                                    /*
                                    string auth = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{ProxyUsername}:{ProxyPassword}"));
                                    args.Request.Headers.SetHeader("Proxy-Authorization", $"Basic {auth}");
                                    Console.WriteLine($"Set proxy authentication for {args.Request.Uri}");
                                    */
                                }
                            };
                        }

                        // Navigation events
                        /*webView.CoreWebView2.NavigationStarting += (s, args) =>
                        {
                            Console.WriteLine($"Navigation started ({webView.Name}): {args.Uri}");
                        };
                        webView.CoreWebView2.NavigationCompleted += (s, args) =>
                        {
                            Console.WriteLine($"Navigation completed ({webView.Name}): Success={args.IsSuccess}, Error={args.WebErrorStatus}, URL={webView.Source}");
                            if (!args.IsSuccess)
                            {
                                MessageBox.Show($"Page load failed ({webView.Name}): {args.WebErrorStatus}", "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            // Force redraw
                            webView.Invalidate();
                        };*/

                        // Enable developer tools (for debugging)
                        // webView.CoreWebView2.OpenDevToolsWindow();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to initialize WebView2 ({webView.Name}): {ex.Message}. Related pages will open in the default browser.", "Initialization Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Console.WriteLine($"WebView2 ({webView.Name}) initialization exception: {ex}");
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
                    MessageBox.Show("Conditions loaded successfully!", "Load", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Load failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                MessageBox.Show("Connection successful!", "Test", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
                MessageBox.Show($"Connection failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonLoadData_Click(object sender, EventArgs e)
        {
            if (conditionsDGV.Rows.Count == 0)
            {
                MessageBox.Show("No conditions added!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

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
                MessageBox.Show("Please enter a stock code.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                    AND t2.name NOT LIKE '%ST%' AND t1.ma250 IS NOT NULL AND t1.ma250::TEXT != 'NaN'";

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

                using var reader = cmd.ExecuteReader();

                var dt = new DataTable();
                // Define DataTable columns
                dt.Columns.Add("ts_code", typeof(string));
                dt.Columns.Add("name", typeof(string));
                dt.Columns.Add("trade_date", typeof(DateTime));
                dt.Columns.Add("glue6_pct", typeof(decimal));
                dt.Columns.Add("turnover_per_volatility_90", typeof(decimal));
                dt.Columns.Add("ma250", typeof(decimal));
                dt.Columns.Add("limit_up_days", typeof(int));
                dt.Columns.Add("pe_ttm", typeof(decimal));
                dt.Columns.Add("industry_detail", typeof(string));
                dt.Columns.Add("listed_days", typeof(int));
                dt.Columns.Add("poc", typeof(decimal));
                dt.Columns.Add("vwap", typeof(decimal));
                dt.Columns.Add("close", typeof(decimal));
                dt.Columns.Add("add_count", typeof(int));
                dt.Columns.Add("minus_count", typeof(int));

                // Manually populate DataTable, handling NaN
                while (reader.Read())
                {
                    var row = dt.NewRow();
                    row["ts_code"] = reader.IsDBNull(0) ? DBNull.Value : reader.GetString(0);
                    row["name"] = reader.IsDBNull(1) ? DBNull.Value : reader.GetString(1);
                    row["trade_date"] = reader.IsDBNull(2) ? DBNull.Value : reader.GetDateTime(2);

                    // Handle NaN for numeric columns
                    try
                    {
                        row["glue6_pct"] = reader.IsDBNull(3) ? DBNull.Value : reader.GetDecimal(3);
                    }
                    catch (InvalidCastException)
                    {
                        row["glue6_pct"] = DBNull.Value; // NaN
                    }

                    try
                    {
                        row["turnover_per_volatility_90"] = reader.IsDBNull(4) ? DBNull.Value : reader.GetDecimal(4);
                    }
                    catch (InvalidCastException)
                    {
                        row["turnover_per_volatility_90"] = DBNull.Value; // NaN
                    }

                    try
                    {
                        row["ma250"] = reader.IsDBNull(5) ? DBNull.Value : reader.GetDecimal(5);
                    }
                    catch (InvalidCastException)
                    {
                        row["ma250"] = DBNull.Value; // NaN
                    }

                    row["limit_up_days"] = reader.IsDBNull(6) ? DBNull.Value : reader.GetInt32(6);

                    try
                    {
                        row["pe_ttm"] = reader.IsDBNull(7) ? DBNull.Value : reader.GetDecimal(7);
                    }
                    catch (InvalidCastException)
                    {
                        row["pe_ttm"] = DBNull.Value; // NaN
                    }

                    row["industry_detail"] = reader.IsDBNull(8) ? DBNull.Value : reader.GetString(8);
                    row["listed_days"] = reader.IsDBNull(9) ? DBNull.Value : reader.GetInt32(9);

                    try
                    {
                        row["poc"] = reader.IsDBNull(10) ? DBNull.Value : reader.GetDecimal(10);
                    }
                    catch (InvalidCastException)
                    {
                        row["poc"] = DBNull.Value; // NaN
                    }

                    try
                    {
                        row["vwap"] = reader.IsDBNull(11) ? DBNull.Value : reader.GetDecimal(11);
                    }
                    catch (InvalidCastException)
                    {
                        row["vwap"] = DBNull.Value; // NaN
                    }

                    try
                    {
                        row["close"] = reader.IsDBNull(12) ? DBNull.Value : reader.GetDecimal(12);
                    }
                    catch (InvalidCastException)
                    {
                        row["close"] = DBNull.Value; // NaN
                    }

                    row["add_count"] = reader.IsDBNull(13) ? DBNull.Value : reader.GetInt32(13);
                    row["minus_count"] = reader.IsDBNull(14) ? DBNull.Value : reader.GetInt32(14);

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
                    MessageBox.Show($"Query successful, returned {dt.Rows.Count} rows.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Query successful, but no data returned. The table may be empty or conditions are too strict.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else if (e.Result is Exception ex)
            {
                MessageBox.Show($"Query failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    Console.WriteLine($"Loading URL ({webView.Name}): {url}");
                    webView.Source = new Uri(url);
                    webView.Invalidate(); // Force redraw
                }
                else
                {
                    MessageBox.Show($"WebView2 ({webView.Name}) not initialized, opening {url} in the default browser.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load page ({webView.Name}): {ex.Message}. Opening {url} in the default browser.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Console.WriteLine($"Page load exception ({webView.Name}): {ex}");
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true });
            }
        }
    }
}