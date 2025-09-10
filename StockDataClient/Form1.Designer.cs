using Microsoft.Web.WebView2.WinForms;

namespace AStockDataClient
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            buttonTestConnection = new Button();
            dateTimePickerStart = new DateTimePicker();
            dateTimePickerEnd = new DateTimePicker();
            buttonLoadData = new Button();
            dataGridView = new DataGridView();
            progressBar = new ProgressBar();
            groupBoxConditions = new GroupBox();
            conditionsDGV = new DataGridView();
            buttonLoadConditions = new Button();
            buttonSaveConditions = new Button();
            buttonDeleteCondition = new Button();
            buttonAddCondition = new Button();
            labelStart = new Label();
            labelEnd = new Label();
            panelConnection = new Panel();
            labelDatabase = new Label();
            textBoxDatabase = new TextBox();
            labelPassword = new Label();
            textBoxPassword = new TextBox();
            labelUser = new Label();
            textBoxUser = new TextBox();
            labelPort = new Label();
            textBoxPort = new TextBox();
            labelHost = new Label();
            textBoxHost = new TextBox();
            splitContainer = new SplitContainer();
            panelTempInput = new Panel();
            buttonTestLoad = new Button();
            textBoxTsCode = new TextBox();
            labelTsCode = new Label();
            tabControl = new TabControl();
            tabPageTradingView = new TabPage();
            webViewTradingView = new WebView2();
            tabPageTDX = new TabPage();
            webViewTDX = new WebView2();
            tabPageTHS = new TabPage();
            webViewTHS = new WebView2();
            tabPageWenCai = new TabPage();
            webViewWenCai = new WebView2();
            tabPageSaoLei = new TabPage();
            webViewSaoLei = new WebView2();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            groupBoxConditions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)conditionsDGV).BeginInit();
            panelConnection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
            splitContainer.Panel1.SuspendLayout();
            splitContainer.Panel2.SuspendLayout();
            splitContainer.SuspendLayout();
            panelTempInput.SuspendLayout();
            tabControl.SuspendLayout();
            tabPageTradingView.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)webViewTradingView).BeginInit();
            tabPageTDX.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)webViewTDX).BeginInit();
            tabPageTHS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)webViewTHS).BeginInit();
            tabPageWenCai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)webViewWenCai).BeginInit();
            tabPageSaoLei.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)webViewSaoLei).BeginInit();
            SuspendLayout();
            // 
            // buttonTestConnection
            // 
            buttonTestConnection.Location = new Point(720, 25);
            buttonTestConnection.Name = "buttonTestConnection";
            buttonTestConnection.Size = new Size(182, 26);
            buttonTestConnection.TabIndex = 0;
            buttonTestConnection.Text = "Test Connectivity";
            buttonTestConnection.UseVisualStyleBackColor = true;
            buttonTestConnection.Click += buttonTestConnection_Click;
            // 
            // dateTimePickerStart
            // 
            dateTimePickerStart.Location = new Point(59, 63);
            dateTimePickerStart.Name = "dateTimePickerStart";
            dateTimePickerStart.Size = new Size(176, 23);
            dateTimePickerStart.TabIndex = 1;
            // 
            // dateTimePickerEnd
            // 
            dateTimePickerEnd.Location = new Point(349, 63);
            dateTimePickerEnd.Name = "dateTimePickerEnd";
            dateTimePickerEnd.Size = new Size(176, 23);
            dateTimePickerEnd.TabIndex = 2;
            // 
            // buttonLoadData
            // 
            buttonLoadData.Location = new Point(720, 60);
            buttonLoadData.Name = "buttonLoadData";
            buttonLoadData.Size = new Size(182, 26);
            buttonLoadData.TabIndex = 3;
            buttonLoadData.Text = "Query Data";
            buttonLoadData.UseVisualStyleBackColor = true;
            buttonLoadData.Click += buttonLoadData_Click;
            // 
            // dataGridView
            // 
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Location = new Point(10, 364);
            dataGridView.Name = "dataGridView";
            dataGridView.RowHeadersWidth = 62;
            dataGridView.Size = new Size(892, 518);
            dataGridView.TabIndex = 4;
            // 
            // progressBar
            // 
            progressBar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            progressBar.Location = new Point(10, 384);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(892, 10);
            progressBar.TabIndex = 5;
            progressBar.Visible = false;
            // 
            // groupBoxConditions
            // 
            groupBoxConditions.Controls.Add(conditionsDGV);
            groupBoxConditions.Location = new Point(10, 92);
            groupBoxConditions.Name = "groupBoxConditions";
            groupBoxConditions.Size = new Size(798, 213);
            groupBoxConditions.TabIndex = 6;
            groupBoxConditions.TabStop = false;
            groupBoxConditions.Text = "Conditions";
            // 
            // conditionsDGV
            // 
            conditionsDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            conditionsDGV.Dock = DockStyle.Fill;
            conditionsDGV.Location = new Point(3, 19);
            conditionsDGV.Name = "conditionsDGV";
            conditionsDGV.RowHeadersWidth = 62;
            conditionsDGV.Size = new Size(792, 191);
            conditionsDGV.TabIndex = 0;
            // 
            // buttonLoadConditions
            // 
            buttonLoadConditions.Location = new Point(814, 175);
            buttonLoadConditions.Name = "buttonLoadConditions";
            buttonLoadConditions.Size = new Size(88, 26);
            buttonLoadConditions.TabIndex = 4;
            buttonLoadConditions.Text = "Load";
            buttonLoadConditions.UseVisualStyleBackColor = true;
            buttonLoadConditions.Click += buttonLoadConditions_Click;
            // 
            // buttonSaveConditions
            // 
            buttonSaveConditions.Location = new Point(814, 207);
            buttonSaveConditions.Name = "buttonSaveConditions";
            buttonSaveConditions.Size = new Size(88, 26);
            buttonSaveConditions.TabIndex = 3;
            buttonSaveConditions.Text = "Save";
            buttonSaveConditions.UseVisualStyleBackColor = true;
            buttonSaveConditions.Click += buttonSaveConditions_Click;
            // 
            // buttonDeleteCondition
            // 
            buttonDeleteCondition.Location = new Point(814, 143);
            buttonDeleteCondition.Name = "buttonDeleteCondition";
            buttonDeleteCondition.Size = new Size(88, 26);
            buttonDeleteCondition.TabIndex = 2;
            buttonDeleteCondition.Text = "Delete Condition";
            buttonDeleteCondition.UseVisualStyleBackColor = true;
            buttonDeleteCondition.Click += buttonDeleteCondition_Click;
            // 
            // buttonAddCondition
            // 
            buttonAddCondition.Location = new Point(814, 111);
            buttonAddCondition.Name = "buttonAddCondition";
            buttonAddCondition.Size = new Size(88, 26);
            buttonAddCondition.TabIndex = 1;
            buttonAddCondition.Text = "Add Condition";
            buttonAddCondition.UseVisualStyleBackColor = true;
            buttonAddCondition.Click += buttonAddCondition_Click;
            // 
            // labelStart
            // 
            labelStart.AutoSize = true;
            labelStart.Location = new Point(15, 65);
            labelStart.Name = "labelStart";
            labelStart.Size = new Size(38, 17);
            labelStart.TabIndex = 7;
            labelStart.Text = "Start:";
            // 
            // labelEnd
            // 
            labelEnd.AutoSize = true;
            labelEnd.Location = new Point(310, 65);
            labelEnd.Name = "labelEnd";
            labelEnd.Size = new Size(33, 17);
            labelEnd.TabIndex = 8;
            labelEnd.Text = "End:";
            // 
            // panelConnection
            // 
            panelConnection.Controls.Add(labelDatabase);
            panelConnection.Controls.Add(textBoxDatabase);
            panelConnection.Controls.Add(labelPassword);
            panelConnection.Controls.Add(textBoxPassword);
            panelConnection.Controls.Add(labelUser);
            panelConnection.Controls.Add(textBoxUser);
            panelConnection.Controls.Add(labelPort);
            panelConnection.Controls.Add(textBoxPort);
            panelConnection.Controls.Add(labelHost);
            panelConnection.Controls.Add(textBoxHost);
            panelConnection.Location = new Point(10, 10);
            panelConnection.Name = "panelConnection";
            panelConnection.Size = new Size(704, 47);
            panelConnection.TabIndex = 9;
            // 
            // labelDatabase
            // 
            labelDatabase.AutoSize = true;
            labelDatabase.Location = new Point(536, 20);
            labelDatabase.Name = "labelDatabase";
            labelDatabase.Size = new Size(63, 17);
            labelDatabase.TabIndex = 10;
            labelDatabase.Text = "Database";
            // 
            // textBoxDatabase
            // 
            textBoxDatabase.Location = new Point(605, 17);
            textBoxDatabase.Name = "textBoxDatabase";
            textBoxDatabase.ReadOnly = true;
            textBoxDatabase.Size = new Size(88, 23);
            textBoxDatabase.TabIndex = 11;
            textBoxDatabase.Text = "my_db";
            // 
            // labelPassword
            // 
            labelPassword.AutoSize = true;
            labelPassword.Location = new Point(372, 20);
            labelPassword.Name = "labelPassword";
            labelPassword.Size = new Size(64, 17);
            labelPassword.TabIndex = 8;
            labelPassword.Text = "Password";
            // 
            // textBoxPassword
            // 
            textBoxPassword.Location = new Point(442, 17);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.PasswordChar = '*';
            textBoxPassword.Size = new Size(88, 23);
            textBoxPassword.TabIndex = 9;
            textBoxPassword.Text = "123456";
            // 
            // labelUser
            // 
            labelUser.AutoSize = true;
            labelUser.Location = new Point(237, 20);
            labelUser.Name = "labelUser";
            labelUser.Size = new Size(35, 17);
            labelUser.TabIndex = 6;
            labelUser.Text = "User";
            // 
            // textBoxUser
            // 
            textBoxUser.Location = new Point(278, 17);
            textBoxUser.Name = "textBoxUser";
            textBoxUser.Size = new Size(88, 23);
            textBoxUser.TabIndex = 7;
            textBoxUser.Text = "postgres";
            // 
            // labelPort
            // 
            labelPort.AutoSize = true;
            labelPort.Location = new Point(140, 20);
            labelPort.Name = "labelPort";
            labelPort.Size = new Size(32, 17);
            labelPort.TabIndex = 4;
            labelPort.Text = "Port";
            // 
            // textBoxPort
            // 
            textBoxPort.Location = new Point(178, 17);
            textBoxPort.Name = "textBoxPort";
            textBoxPort.Size = new Size(53, 23);
            textBoxPort.TabIndex = 5;
            textBoxPort.Text = "5432";
            // 
            // labelHost
            // 
            labelHost.AutoSize = true;
            labelHost.Location = new Point(5, 20);
            labelHost.Name = "labelHost";
            labelHost.Size = new Size(35, 17);
            labelHost.TabIndex = 2;
            labelHost.Text = "Host";
            // 
            // textBoxHost
            // 
            textBoxHost.Location = new Point(46, 17);
            textBoxHost.Name = "textBoxHost";
            textBoxHost.Size = new Size(88, 23);
            textBoxHost.TabIndex = 3;
            textBoxHost.Text = "localhost";
            // 
            // splitContainer
            // 
            splitContainer.Dock = DockStyle.Fill;
            splitContainer.Location = new Point(0, 0);
            splitContainer.Name = "splitContainer";
            // 
            // splitContainer.Panel1
            // 
            splitContainer.Panel1.Controls.Add(buttonLoadConditions);
            splitContainer.Panel1.Controls.Add(buttonSaveConditions);
            splitContainer.Panel1.Controls.Add(buttonDeleteCondition);
            splitContainer.Panel1.Controls.Add(dataGridView);
            splitContainer.Panel1.Controls.Add(buttonAddCondition);
            splitContainer.Panel1.Controls.Add(groupBoxConditions);
            splitContainer.Panel1.Controls.Add(labelEnd);
            splitContainer.Panel1.Controls.Add(labelStart);
            splitContainer.Panel1.Controls.Add(buttonLoadData);
            splitContainer.Panel1.Controls.Add(dateTimePickerEnd);
            splitContainer.Panel1.Controls.Add(dateTimePickerStart);
            splitContainer.Panel1.Controls.Add(progressBar);
            splitContainer.Panel1.Controls.Add(panelConnection);
            splitContainer.Panel1.Controls.Add(buttonTestConnection);
            splitContainer.Panel1.Controls.Add(panelTempInput);
            // 
            // splitContainer.Panel2
            // 
            splitContainer.Panel2.Controls.Add(tabControl);
            splitContainer.Size = new Size(2328, 934);
            splitContainer.SplitterDistance = 907;
            splitContainer.TabIndex = 10;
            // 
            // panelTempInput
            // 
            panelTempInput.Controls.Add(buttonTestLoad);
            panelTempInput.Controls.Add(textBoxTsCode);
            panelTempInput.Controls.Add(labelTsCode);
            panelTempInput.Location = new Point(10, 322);
            panelTempInput.Name = "panelTempInput";
            panelTempInput.Size = new Size(426, 27);
            panelTempInput.TabIndex = 10;
            // 
            // buttonTestLoad
            // 
            buttonTestLoad.Location = new Point(168, 1);
            buttonTestLoad.Name = "buttonTestLoad";
            buttonTestLoad.Size = new Size(88, 26);
            buttonTestLoad.TabIndex = 2;
            buttonTestLoad.Text = "Query";
            buttonTestLoad.UseVisualStyleBackColor = true;
            buttonTestLoad.Click += buttonTestLoad_Click;
            // 
            // textBoxTsCode
            // 
            textBoxTsCode.Location = new Point(53, 3);
            textBoxTsCode.Name = "textBoxTsCode";
            textBoxTsCode.Size = new Size(100, 23);
            textBoxTsCode.TabIndex = 1;
            textBoxTsCode.KeyPress += textBoxTsCode_KeyPress;
            // 
            // labelTsCode
            // 
            labelTsCode.AutoSize = true;
            labelTsCode.Location = new Point(5, 6);
            labelTsCode.Name = "labelTsCode";
            labelTsCode.Size = new Size(42, 17);
            labelTsCode.TabIndex = 0;
            labelTsCode.Text = "Code:";
            // 
            // tabControl
            // 
            tabControl.Controls.Add(tabPageTradingView);
            tabControl.Controls.Add(tabPageTDX);
            tabControl.Controls.Add(tabPageTHS);
            tabControl.Controls.Add(tabPageWenCai);
            tabControl.Controls.Add(tabPageSaoLei);
            tabControl.Dock = DockStyle.Fill;
            tabControl.Location = new Point(0, 0);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(1417, 934);
            tabControl.TabIndex = 0;
            // 
            // tabPageTradingView
            // 
            tabPageTradingView.Controls.Add(webViewTradingView);
            tabPageTradingView.Location = new Point(4, 26);
            tabPageTradingView.Name = "tabPageTradingView";
            tabPageTradingView.Padding = new Padding(3);
            tabPageTradingView.Size = new Size(1409, 904);
            tabPageTradingView.TabIndex = 0;
            tabPageTradingView.Text = "TradingView";
            tabPageTradingView.UseVisualStyleBackColor = true;
            // 
            // webViewTradingView
            // 
            webViewTradingView.AllowExternalDrop = true;
            webViewTradingView.CreationProperties = null;
            webViewTradingView.DefaultBackgroundColor = Color.White;
            webViewTradingView.Dock = DockStyle.Fill;
            webViewTradingView.Location = new Point(3, 3);
            webViewTradingView.Name = "webViewTradingView";
            webViewTradingView.Size = new Size(1403, 898);
            webViewTradingView.TabIndex = 0;
            webViewTradingView.ZoomFactor = 1D;
            // 
            // tabPageTDX
            // 
            tabPageTDX.Controls.Add(webViewTDX);
            tabPageTDX.Location = new Point(4, 26);
            tabPageTDX.Name = "tabPageTDX";
            tabPageTDX.Padding = new Padding(3);
            tabPageTDX.Size = new Size(1409, 817);
            tabPageTDX.TabIndex = 1;
            tabPageTDX.Text = "TDX";
            tabPageTDX.UseVisualStyleBackColor = true;
            // 
            // webViewTDX
            // 
            webViewTDX.AllowExternalDrop = true;
            webViewTDX.CreationProperties = null;
            webViewTDX.DefaultBackgroundColor = Color.White;
            webViewTDX.Dock = DockStyle.Fill;
            webViewTDX.Location = new Point(3, 3);
            webViewTDX.Name = "webViewTDX";
            webViewTDX.Size = new Size(1403, 811);
            webViewTDX.TabIndex = 0;
            webViewTDX.ZoomFactor = 1D;
            // 
            // tabPageTHS
            // 
            tabPageTHS.Controls.Add(webViewTHS);
            tabPageTHS.Location = new Point(4, 26);
            tabPageTHS.Name = "tabPageTHS";
            tabPageTHS.Padding = new Padding(3);
            tabPageTHS.Size = new Size(1409, 817);
            tabPageTHS.TabIndex = 2;
            tabPageTHS.Text = "THS F10";
            tabPageTHS.UseVisualStyleBackColor = true;
            // 
            // webViewTHS
            // 
            webViewTHS.AllowExternalDrop = true;
            webViewTHS.CreationProperties = null;
            webViewTHS.DefaultBackgroundColor = Color.White;
            webViewTHS.Dock = DockStyle.Fill;
            webViewTHS.Location = new Point(3, 3);
            webViewTHS.Name = "webViewTHS";
            webViewTHS.Size = new Size(1403, 811);
            webViewTHS.TabIndex = 0;
            webViewTHS.ZoomFactor = 1D;
            // 
            // tabPageWenCai
            // 
            tabPageWenCai.Controls.Add(webViewWenCai);
            tabPageWenCai.Location = new Point(4, 26);
            tabPageWenCai.Name = "tabPageWenCai";
            tabPageWenCai.Padding = new Padding(3);
            tabPageWenCai.Size = new Size(1409, 817);
            tabPageWenCai.TabIndex = 2;
            tabPageWenCai.Text = "WenCai";
            tabPageWenCai.UseVisualStyleBackColor = true;
            // 
            // webViewWenCai
            // 
            webViewWenCai.AllowExternalDrop = true;
            webViewWenCai.CreationProperties = null;
            webViewWenCai.DefaultBackgroundColor = Color.White;
            webViewWenCai.Dock = DockStyle.Fill;
            webViewWenCai.Location = new Point(3, 3);
            webViewWenCai.Name = "webViewWenCai";
            webViewWenCai.Size = new Size(1403, 811);
            webViewWenCai.TabIndex = 0;
            webViewWenCai.ZoomFactor = 1D;
            // 
            // tabPageSaoLei
            // 
            tabPageSaoLei.Controls.Add(webViewSaoLei);
            tabPageSaoLei.Location = new Point(4, 26);
            tabPageSaoLei.Name = "tabPageSaoLei";
            tabPageSaoLei.Padding = new Padding(3);
            tabPageSaoLei.Size = new Size(1409, 817);
            tabPageSaoLei.TabIndex = 2;
            tabPageSaoLei.Text = "SaoLei";
            tabPageSaoLei.UseVisualStyleBackColor = true;
            // 
            // webViewSaoLei
            // 
            webViewSaoLei.AllowExternalDrop = true;
            webViewSaoLei.CreationProperties = null;
            webViewSaoLei.DefaultBackgroundColor = Color.White;
            webViewSaoLei.Dock = DockStyle.Fill;
            webViewSaoLei.Location = new Point(3, 3);
            webViewSaoLei.Name = "webViewSaoLei";
            webViewSaoLei.Size = new Size(1403, 811);
            webViewSaoLei.TabIndex = 0;
            webViewSaoLei.ZoomFactor = 1D;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2328, 934);
            Controls.Add(splitContainer);
            Name = "Form1";
            Text = "StockDataClient";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            groupBoxConditions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)conditionsDGV).EndInit();
            panelConnection.ResumeLayout(false);
            panelConnection.PerformLayout();
            splitContainer.Panel1.ResumeLayout(false);
            splitContainer.Panel1.PerformLayout();
            splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
            splitContainer.ResumeLayout(false);
            panelTempInput.ResumeLayout(false);
            panelTempInput.PerformLayout();
            tabControl.ResumeLayout(false);
            tabPageTradingView.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)webViewTradingView).EndInit();
            tabPageTDX.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)webViewTDX).EndInit();
            tabPageTHS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)webViewTHS).EndInit();
            tabPageWenCai.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)webViewWenCai).EndInit();
            tabPageSaoLei.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)webViewSaoLei).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button buttonTestConnection;
        private DateTimePicker dateTimePickerStart;
        private DateTimePicker dateTimePickerEnd;
        private Button buttonLoadData;
        private DataGridView dataGridView;
        private ProgressBar progressBar;
        private GroupBox groupBoxConditions;
        private DataGridView conditionsDGV;
        private Button buttonAddCondition;
        private Button buttonDeleteCondition;
        private Label labelStart;
        private Label labelEnd;
        private Panel panelConnection;
        private Label labelHost;
        private TextBox textBoxHost;
        private Label labelPort;
        private TextBox textBoxPort;
        private Label labelUser;
        private TextBox textBoxUser;
        private Label labelPassword;
        private TextBox textBoxPassword;
        private Label labelDatabase;
        private TextBox textBoxDatabase;
        private Button buttonSaveConditions;
        private Button buttonLoadConditions;
        private SplitContainer splitContainer;
        private Panel panelTempInput;
        private Label labelTsCode;
        private TextBox textBoxTsCode;
        private Button buttonTestLoad;
        private TabControl tabControl;
        private TabPage tabPageTradingView;
        private WebView2 webViewTradingView;
        private TabPage tabPageTDX;
        private WebView2 webViewTDX;
        private TabPage tabPageTHS;
        private WebView2 webViewTHS;
        private TabPage tabPageWenCai;
        private WebView2 webViewWenCai;
        private TabPage tabPageSaoLei;
        private WebView2 webViewSaoLei;
    }
}