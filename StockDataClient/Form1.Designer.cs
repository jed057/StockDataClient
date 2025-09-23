namespace StockDataClient
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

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
            panelHotPlates = new Panel();
            labelDppj = new Label();
            hotPlatesDGV = new DataGridView();
            buttonRefreshHotPlates = new Button();
            groupBoxPlates = new GroupBox();
            comboIndustry = new ComboBox();
            comboConcept = new ComboBox();
            comboStyle = new ComboBox();
            comboIndex = new ComboBox();
            comboRegion = new ComboBox();
            comboCustom = new ComboBox();
            panel1 = new Panel();
            panelTempInput = new Panel();
            labelSelectedPlates = new Label();
            textBoxTsCode = new TextBox();
            tabControl = new TabControl();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            groupBoxConditions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)conditionsDGV).BeginInit();
            panelConnection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
            splitContainer.Panel1.SuspendLayout();
            splitContainer.Panel2.SuspendLayout();
            splitContainer.SuspendLayout();
            panelHotPlates.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)hotPlatesDGV).BeginInit();
            groupBoxPlates.SuspendLayout();
            panelTempInput.SuspendLayout();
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
            dateTimePickerStart.CustomFormat = "yyyy-MM-dd";
            dateTimePickerStart.Format = DateTimePickerFormat.Custom;
            dateTimePickerStart.Location = new Point(59, 350);
            dateTimePickerStart.Name = "dateTimePickerStart";
            dateTimePickerStart.Size = new Size(176, 23);
            dateTimePickerStart.TabIndex = 1;
            dateTimePickerStart.Value = new DateTime(2025, 9, 11, 14, 18, 7, 75);
            // 
            // dateTimePickerEnd
            // 
            dateTimePickerEnd.CustomFormat = "yyyy-MM-dd";
            dateTimePickerEnd.Format = DateTimePickerFormat.Custom;
            dateTimePickerEnd.Location = new Point(349, 350);
            dateTimePickerEnd.Name = "dateTimePickerEnd";
            dateTimePickerEnd.Size = new Size(200, 23);
            dateTimePickerEnd.TabIndex = 2;
            dateTimePickerEnd.Value = new DateTime(2025, 9, 11, 14, 18, 7, 77);
            // 
            // buttonLoadData
            // 
            buttonLoadData.Location = new Point(720, 347);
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
            dataGridView.Location = new Point(10, 681);
            dataGridView.Name = "dataGridView";
            dataGridView.RowHeadersWidth = 62;
            dataGridView.Size = new Size(892, 397);
            dataGridView.TabIndex = 4;
            // 
            // progressBar
            // 
            progressBar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            progressBar.Location = new Point(721, 12);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(179, 10);
            progressBar.TabIndex = 5;
            progressBar.Visible = false;
            // 
            // groupBoxConditions
            // 
            groupBoxConditions.Controls.Add(conditionsDGV);
            groupBoxConditions.Location = new Point(10, 379);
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
            buttonLoadConditions.Location = new Point(814, 462);
            buttonLoadConditions.Name = "buttonLoadConditions";
            buttonLoadConditions.Size = new Size(88, 26);
            buttonLoadConditions.TabIndex = 4;
            buttonLoadConditions.Text = "Load";
            buttonLoadConditions.UseVisualStyleBackColor = true;
            buttonLoadConditions.Click += buttonLoadConditions_Click;
            // 
            // buttonSaveConditions
            // 
            buttonSaveConditions.Location = new Point(814, 494);
            buttonSaveConditions.Name = "buttonSaveConditions";
            buttonSaveConditions.Size = new Size(88, 26);
            buttonSaveConditions.TabIndex = 3;
            buttonSaveConditions.Text = "Save";
            buttonSaveConditions.UseVisualStyleBackColor = true;
            buttonSaveConditions.Click += buttonSaveConditions_Click;
            // 
            // buttonDeleteCondition
            // 
            buttonDeleteCondition.Location = new Point(814, 430);
            buttonDeleteCondition.Name = "buttonDeleteCondition";
            buttonDeleteCondition.Size = new Size(88, 26);
            buttonDeleteCondition.TabIndex = 2;
            buttonDeleteCondition.Text = "Delete Condition";
            buttonDeleteCondition.UseVisualStyleBackColor = true;
            buttonDeleteCondition.Click += buttonDeleteCondition_Click;
            // 
            // buttonAddCondition
            // 
            buttonAddCondition.Location = new Point(814, 398);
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
            labelStart.Location = new Point(15, 352);
            labelStart.Name = "labelStart";
            labelStart.Size = new Size(38, 17);
            labelStart.TabIndex = 7;
            labelStart.Text = "Start:";
            // 
            // labelEnd
            // 
            labelEnd.AutoSize = true;
            labelEnd.Location = new Point(310, 352);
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
            splitContainer.Panel1.Controls.Add(panelHotPlates);
            splitContainer.Panel1.Controls.Add(progressBar);
            splitContainer.Panel1.Controls.Add(groupBoxPlates);
            splitContainer.Panel1.Controls.Add(panel1);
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
            splitContainer.Panel1.Controls.Add(panelConnection);
            splitContainer.Panel1.Controls.Add(buttonTestConnection);
            splitContainer.Panel1.Controls.Add(panelTempInput);
            // 
            // splitContainer.Panel2
            // 
            splitContainer.Panel2.Controls.Add(tabControl);
            splitContainer.Size = new Size(2328, 1370);
            splitContainer.SplitterDistance = 907;
            splitContainer.TabIndex = 10;
            // 
            // panelHotPlates
            // 
            panelHotPlates.Controls.Add(labelDppj);
            panelHotPlates.Controls.Add(hotPlatesDGV);
            panelHotPlates.Controls.Add(buttonRefreshHotPlates);
            panelHotPlates.Location = new Point(10, 63);
            panelHotPlates.Name = "panelHotPlates";
            panelHotPlates.Size = new Size(892, 200);
            panelHotPlates.TabIndex = 13;
            // 
            // labelDppj
            // 
            labelDppj.AutoSize = true;
            labelDppj.Location = new Point(3, 3);
            labelDppj.Name = "labelDppj";
            labelDppj.Size = new Size(0, 17);
            labelDppj.TabIndex = 2;
            // 
            // hotPlatesDGV
            // 
            hotPlatesDGV.AllowUserToAddRows = false;
            hotPlatesDGV.AllowUserToResizeRows = false;
            hotPlatesDGV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            hotPlatesDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            hotPlatesDGV.Location = new Point(3, 32);
            hotPlatesDGV.Name = "hotPlatesDGV";
            hotPlatesDGV.ReadOnly = true;
            hotPlatesDGV.RowHeadersVisible = false;
            hotPlatesDGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            hotPlatesDGV.Size = new Size(886, 165);
            hotPlatesDGV.TabIndex = 0;
            hotPlatesDGV.CellClick += HotPlatesDGV_CellClick;
            hotPlatesDGV.CellFormatting += HotPlatesDGV_CellFormatting;
            hotPlatesDGV.RowPrePaint += HotPlatesDGV_RowPrePaint;
            // 
            // buttonRefreshHotPlates
            // 
            buttonRefreshHotPlates.Location = new Point(790, 3);
            buttonRefreshHotPlates.Name = "buttonRefreshHotPlates";
            buttonRefreshHotPlates.Size = new Size(96, 26);
            buttonRefreshHotPlates.TabIndex = 1;
            buttonRefreshHotPlates.Text = "Refresh Hot Plates";
            buttonRefreshHotPlates.UseVisualStyleBackColor = true;
            buttonRefreshHotPlates.Click += buttonRefreshHotPlates_Click;
            // 
            // groupBoxPlates
            // 
            groupBoxPlates.Controls.Add(comboIndustry);
            groupBoxPlates.Controls.Add(comboConcept);
            groupBoxPlates.Controls.Add(comboStyle);
            groupBoxPlates.Controls.Add(comboIndex);
            groupBoxPlates.Controls.Add(comboRegion);
            groupBoxPlates.Controls.Add(comboCustom);
            groupBoxPlates.Location = new Point(10, 263);
            groupBoxPlates.Name = "groupBoxPlates";
            groupBoxPlates.Size = new Size(892, 80);
            groupBoxPlates.TabIndex = 12;
            groupBoxPlates.TabStop = false;
            groupBoxPlates.Text = "Plate Filters";
            // 
            // comboIndustry
            // 
            comboIndustry.DropDownStyle = ComboBoxStyle.DropDownList;
            comboIndustry.Items.AddRange(new object[] { "All" });
            comboIndustry.Location = new Point(6, 25);
            comboIndustry.Name = "comboIndustry";
            comboIndustry.Size = new Size(140, 25);
            comboIndustry.TabIndex = 0;
            // 
            // comboConcept
            // 
            comboConcept.DropDownStyle = ComboBoxStyle.DropDownList;
            comboConcept.Items.AddRange(new object[] { "All" });
            comboConcept.Location = new Point(152, 25);
            comboConcept.Name = "comboConcept";
            comboConcept.Size = new Size(140, 25);
            comboConcept.TabIndex = 1;
            // 
            // comboStyle
            // 
            comboStyle.DropDownStyle = ComboBoxStyle.DropDownList;
            comboStyle.Items.AddRange(new object[] { "All" });
            comboStyle.Location = new Point(298, 25);
            comboStyle.Name = "comboStyle";
            comboStyle.Size = new Size(140, 25);
            comboStyle.TabIndex = 2;
            // 
            // comboIndex
            // 
            comboIndex.DropDownStyle = ComboBoxStyle.DropDownList;
            comboIndex.Items.AddRange(new object[] { "All" });
            comboIndex.Location = new Point(444, 25);
            comboIndex.Name = "comboIndex";
            comboIndex.Size = new Size(140, 25);
            comboIndex.TabIndex = 3;
            // 
            // comboRegion
            // 
            comboRegion.DropDownStyle = ComboBoxStyle.DropDownList;
            comboRegion.Items.AddRange(new object[] { "All" });
            comboRegion.Location = new Point(590, 25);
            comboRegion.Name = "comboRegion";
            comboRegion.Size = new Size(140, 25);
            comboRegion.TabIndex = 4;
            // 
            // comboCustom
            // 
            comboCustom.DropDownStyle = ComboBoxStyle.DropDownList;
            comboCustom.Items.AddRange(new object[] { "All" });
            comboCustom.Location = new Point(736, 25);
            comboCustom.Name = "comboCustom";
            comboCustom.Size = new Size(140, 25);
            comboCustom.TabIndex = 5;
            // 
            // panel1
            // 
            panel1.Location = new Point(10, 1084);
            panel1.Name = "panel1";
            panel1.Size = new Size(892, 283);
            panel1.TabIndex = 11;
            // 
            // panelTempInput
            // 
            panelTempInput.Controls.Add(labelSelectedPlates);
            panelTempInput.Controls.Add(textBoxTsCode);
            panelTempInput.Location = new Point(10, 595);
            panelTempInput.Name = "panelTempInput";
            panelTempInput.Size = new Size(892, 80);
            panelTempInput.TabIndex = 10;
            // 
            // labelSelectedPlates
            // 
            labelSelectedPlates.Location = new Point(77, 0);
            labelSelectedPlates.Name = "labelSelectedPlates";
            labelSelectedPlates.Size = new Size(815, 80);
            labelSelectedPlates.TabIndex = 3;
            // 
            // textBoxTsCode
            // 
            textBoxTsCode.Location = new Point(3, 3);
            textBoxTsCode.Name = "textBoxTsCode";
            textBoxTsCode.Size = new Size(67, 23);
            textBoxTsCode.TabIndex = 1;
            textBoxTsCode.KeyPress += textBoxTsCode_KeyPress;
            // 
            // tabControl
            // 
            tabControl.Dock = DockStyle.Fill;
            tabControl.Location = new Point(0, 0);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(1417, 1370);
            tabControl.TabIndex = 0;
            tabControl.SelectedIndexChanged += TabControl_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2328, 1370);
            Controls.Add(splitContainer);
            Name = "Form1";
            Text = "StockDataClient";
            WindowState = FormWindowState.Maximized;
            Load += Form1_Load;
            Resize += Form1_Resize;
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
            panelHotPlates.ResumeLayout(false);
            panelHotPlates.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)hotPlatesDGV).EndInit();
            groupBoxPlates.ResumeLayout(false);
            panelTempInput.ResumeLayout(false);
            panelTempInput.PerformLayout();
            ResumeLayout(false);
        }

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
        private TextBox textBoxTsCode;
        private TabControl tabControl;
        private Panel panel1;
        private GroupBox groupBoxPlates;
        private ComboBox comboIndustry;
        private ComboBox comboConcept;
        private ComboBox comboStyle;
        private ComboBox comboIndex;
        private ComboBox comboRegion;
        private ComboBox comboCustom;
        private Label labelSelectedPlates;
        private Panel panelHotPlates;
        private Label labelDppj;
        private DataGridView hotPlatesDGV;
        private Button buttonRefreshHotPlates;
    }
}