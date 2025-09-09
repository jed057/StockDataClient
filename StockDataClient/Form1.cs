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
using Npgsql;
using NpgsqlTypes;

namespace AStockDataClient
{
    public partial class Form1 : Form
    {
        private BackgroundWorker backgroundWorker;
        private string connectionString;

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

        // List of table names for combo
        private List<string> tableNames = new List<string>
        {
            "daily_key_tech_factors", "daily_finances", "daily_fundamentals",
            "daily_hfq_kline_data", "daily_foreign_holdings"
        };

        // Class for serializing conditions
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
            dataGridView.AllowUserToAddRows = false; // No new row for data view

            // Conditions DGV setup (done here for runtime, but can be in designer)
            var logicCol = new DataGridViewComboBoxColumn
            {
                Name = "Logic",
                HeaderText = "Logic Operator",
                DataSource = new string[] { "", "AND", "OR" },
                FlatStyle = FlatStyle.Flat,
                Width = 100 // Adjusted for visibility
            };
            var tableCol = new DataGridViewComboBoxColumn
            {
                Name = "Table",
                HeaderText = "Table",
                DataSource = tableNames,
                FlatStyle = FlatStyle.Flat,
                Width = 200 // Widened to ensure table names are fully visible
            };
            var fieldCol = new DataGridViewComboBoxColumn
            {
                Name = "Field",
                HeaderText = "Field",
                FlatStyle = FlatStyle.Flat,
                Width = 200 // Widened to ensure field names are fully visible
            };
            var opCol = new DataGridViewComboBoxColumn
            {
                Name = "Op",
                HeaderText = "Operator",
                DataSource = new string[] { ">", "<", ">=", "<=", "=", "LIKE" },
                FlatStyle = FlatStyle.Flat,
                Width = 100 // Adjusted for visibility
            };
            var valueCol = new DataGridViewTextBoxColumn
            {
                Name = "Value",
                HeaderText = "Value",
                Width = 150 // Adjusted for visibility
            };

            conditionsDGV.Columns.Add(logicCol);
            conditionsDGV.Columns.Add(tableCol);
            conditionsDGV.Columns.Add(fieldCol);
            conditionsDGV.Columns.Add(opCol);
            conditionsDGV.Columns.Add(valueCol);

            conditionsDGV.RowHeadersVisible = false; // Hide row header arrows
            conditionsDGV.CellValueChanged += ConditionsDGV_CellValueChanged;
            conditionsDGV.AllowUserToAddRows = false;

            // Default dates
            dateTimePickerStart.Value = new DateTime(2025, 9, 8);
            dateTimePickerEnd.Value = new DateTime(2025, 9, 8);

            // Format pickers
            dateTimePickerStart.Format = DateTimePickerFormat.Custom;
            dateTimePickerStart.CustomFormat = "yyyy-MM-dd";
            dateTimePickerEnd.Format = DateTimePickerFormat.Custom;
            dateTimePickerEnd.CustomFormat = "yyyy-MM-dd";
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
                    fieldCell.Value = null; // Reset
                }
            }
        }

        private void buttonAddCondition_Click(object sender, EventArgs e)
        {
            int index = conditionsDGV.Rows.Add(); // 添加新行并获取索引
            conditionsDGV.Rows[index].Cells["Logic"].Value = ""; // 默认空逻辑运算符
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
                Filter = "JSON files (*.json)|*.json",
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
                Filter = "JSON files (*.json)|*.json",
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

                        // Trigger cell change for field update if table selected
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

                // Query max trade_date for default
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
            if (backgroundWorker.IsBusy) return;

            progressBar.Style = ProgressBarStyle.Marquee;
            progressBar.Visible = true;
            dataGridView.DataSource = null;

            connectionString = BuildConnectionString();
            backgroundWorker.RunWorkerAsync();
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

                // Add user conditions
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
                    MessageBox.Show($"Query completed successfully. {dt.Rows.Count} rows returned.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Query completed successfully, but no data was returned. The tables may be empty or the conditions may be too restrictive.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else if (e.Result is Exception ex)
            {
                MessageBox.Show($"Query failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}