// Form1.Designer.cs (updated layout for better conditionsDGV height and added save/load buttons)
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
            buttonLoadConditions = new Button();
            buttonSaveConditions = new Button();
            buttonDeleteCondition = new Button();
            buttonAddCondition = new Button();
            conditionsDGV = new DataGridView();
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
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            groupBoxConditions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)conditionsDGV).BeginInit();
            panelConnection.SuspendLayout();
            SuspendLayout();
            // 
            // buttonTestConnection
            // 
            buttonTestConnection.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonTestConnection.Location = new Point(1463, 14);
            buttonTestConnection.Name = "buttonTestConnection";
            buttonTestConnection.Size = new Size(105, 26);
            buttonTestConnection.TabIndex = 0;
            buttonTestConnection.Text = "Test Connection";
            buttonTestConnection.UseVisualStyleBackColor = true;
            buttonTestConnection.Click += buttonTestConnection_Click;
            // 
            // dateTimePickerStart
            // 
            dateTimePickerStart.Location = new Point(85, 63);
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
            buttonLoadData.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonLoadData.Location = new Point(1473, 60);
            buttonLoadData.Name = "buttonLoadData";
            buttonLoadData.Size = new Size(105, 26);
            buttonLoadData.TabIndex = 3;
            buttonLoadData.Text = "Load Data";
            buttonLoadData.UseVisualStyleBackColor = true;
            buttonLoadData.Click += buttonLoadData_Click;
            // 
            // dataGridView
            // 
            dataGridView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Location = new Point(10, 232);
            dataGridView.Name = "dataGridView";
            dataGridView.RowHeadersWidth = 62;
            dataGridView.Size = new Size(1571, 384);
            dataGridView.TabIndex = 4;
            // 
            // progressBar
            // 
            progressBar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            progressBar.Location = new Point(10, 622);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(1571, 10);
            progressBar.TabIndex = 5;
            progressBar.Visible = false;
            // 
            // groupBoxConditions
            // 
            groupBoxConditions.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxConditions.Controls.Add(buttonLoadConditions);
            groupBoxConditions.Controls.Add(buttonSaveConditions);
            groupBoxConditions.Controls.Add(buttonDeleteCondition);
            groupBoxConditions.Controls.Add(buttonAddCondition);
            groupBoxConditions.Controls.Add(conditionsDGV);
            groupBoxConditions.Location = new Point(10, 92);
            groupBoxConditions.Name = "groupBoxConditions";
            groupBoxConditions.Size = new Size(1571, 134);
            groupBoxConditions.TabIndex = 6;
            groupBoxConditions.TabStop = false;
            groupBoxConditions.Text = "Conditions";
            // 
            // buttonLoadConditions
            // 
            buttonLoadConditions.Location = new Point(870, 90);
            buttonLoadConditions.Name = "buttonLoadConditions";
            buttonLoadConditions.Size = new Size(88, 26);
            buttonLoadConditions.TabIndex = 4;
            buttonLoadConditions.Text = "Load";
            buttonLoadConditions.UseVisualStyleBackColor = true;
            buttonLoadConditions.Click += buttonLoadConditions_Click;
            // 
            // buttonSaveConditions
            // 
            buttonSaveConditions.Location = new Point(776, 90);
            buttonSaveConditions.Name = "buttonSaveConditions";
            buttonSaveConditions.Size = new Size(88, 26);
            buttonSaveConditions.TabIndex = 3;
            buttonSaveConditions.Text = "Save";
            buttonSaveConditions.UseVisualStyleBackColor = true;
            buttonSaveConditions.Click += buttonSaveConditions_Click;
            // 
            // buttonDeleteCondition
            // 
            buttonDeleteCondition.Location = new Point(870, 35);
            buttonDeleteCondition.Name = "buttonDeleteCondition";
            buttonDeleteCondition.Size = new Size(88, 26);
            buttonDeleteCondition.TabIndex = 2;
            buttonDeleteCondition.Text = "Delete Condition";
            buttonDeleteCondition.UseVisualStyleBackColor = true;
            buttonDeleteCondition.Click += buttonDeleteCondition_Click;
            // 
            // buttonAddCondition
            // 
            buttonAddCondition.Location = new Point(776, 35);
            buttonAddCondition.Name = "buttonAddCondition";
            buttonAddCondition.Size = new Size(88, 26);
            buttonAddCondition.TabIndex = 1;
            buttonAddCondition.Text = "Add Condition";
            buttonAddCondition.UseVisualStyleBackColor = true;
            buttonAddCondition.Click += buttonAddCondition_Click;
            // 
            // conditionsDGV
            // 
            conditionsDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            conditionsDGV.Location = new Point(5, 22);
            conditionsDGV.Name = "conditionsDGV";
            conditionsDGV.RowHeadersWidth = 62;
            conditionsDGV.Size = new Size(765, 106);
            conditionsDGV.TabIndex = 0;
            // 
            // labelStart
            // 
            labelStart.AutoSize = true;
            labelStart.Location = new Point(10, 65);
            labelStart.Name = "labelStart";
            labelStart.Size = new Size(69, 17);
            labelStart.TabIndex = 7;
            labelStart.Text = "Start Date:";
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
            panelConnection.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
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
            panelConnection.Controls.Add(buttonTestConnection);
            panelConnection.Location = new Point(10, 10);
            panelConnection.Name = "panelConnection";
            panelConnection.Size = new Size(1571, 47);
            panelConnection.TabIndex = 9;
            // 
            // labelDatabase
            // 
            labelDatabase.AutoSize = true;
            labelDatabase.Location = new Point(539, 20);
            labelDatabase.Name = "labelDatabase";
            labelDatabase.Size = new Size(63, 17);
            labelDatabase.TabIndex = 10;
            labelDatabase.Text = "Database";
            // 
            // textBoxDatabase
            // 
            textBoxDatabase.Location = new Point(608, 17);
            textBoxDatabase.Name = "textBoxDatabase";
            textBoxDatabase.ReadOnly = true;
            textBoxDatabase.Size = new Size(88, 23);
            textBoxDatabase.TabIndex = 11;
            textBoxDatabase.Text = "my_db";
            // 
            // labelPassword
            // 
            labelPassword.AutoSize = true;
            labelPassword.Location = new Point(375, 20);
            labelPassword.Name = "labelPassword";
            labelPassword.Size = new Size(64, 17);
            labelPassword.TabIndex = 8;
            labelPassword.Text = "Password";
            // 
            // textBoxPassword
            // 
            textBoxPassword.Location = new Point(445, 17);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.PasswordChar = '*';
            textBoxPassword.Size = new Size(88, 23);
            textBoxPassword.TabIndex = 9;
            // 
            // labelUser
            // 
            labelUser.AutoSize = true;
            labelUser.Location = new Point(240, 20);
            labelUser.Name = "labelUser";
            labelUser.Size = new Size(35, 17);
            labelUser.TabIndex = 6;
            labelUser.Text = "User";
            // 
            // textBoxUser
            // 
            textBoxUser.Location = new Point(281, 17);
            textBoxUser.Name = "textBoxUser";
            textBoxUser.Size = new Size(88, 23);
            textBoxUser.TabIndex = 7;
            textBoxUser.Text = "postgres";
            // 
            // labelPort
            // 
            labelPort.AutoSize = true;
            labelPort.Location = new Point(143, 20);
            labelPort.Name = "labelPort";
            labelPort.Size = new Size(32, 17);
            labelPort.TabIndex = 4;
            labelPort.Text = "Port";
            // 
            // textBoxPort
            // 
            textBoxPort.Location = new Point(181, 17);
            textBoxPort.Name = "textBoxPort";
            textBoxPort.Size = new Size(53, 23);
            textBoxPort.TabIndex = 5;
            textBoxPort.Text = "5432";
            // 
            // labelHost
            // 
            labelHost.AutoSize = true;
            labelHost.Location = new Point(10, 20);
            labelHost.Name = "labelHost";
            labelHost.Size = new Size(35, 17);
            labelHost.TabIndex = 2;
            labelHost.Text = "Host";
            // 
            // textBoxHost
            // 
            textBoxHost.Location = new Point(49, 17);
            textBoxHost.Name = "textBoxHost";
            textBoxHost.Size = new Size(88, 23);
            textBoxHost.TabIndex = 3;
            textBoxHost.Text = "localhost";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1592, 642);
            Controls.Add(panelConnection);
            Controls.Add(labelEnd);
            Controls.Add(labelStart);
            Controls.Add(groupBoxConditions);
            Controls.Add(progressBar);
            Controls.Add(dataGridView);
            Controls.Add(buttonLoadData);
            Controls.Add(dateTimePickerEnd);
            Controls.Add(dateTimePickerStart);
            Name = "Form1";
            Text = "A Stock Data Client";
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            groupBoxConditions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)conditionsDGV).EndInit();
            panelConnection.ResumeLayout(false);
            panelConnection.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonTestConnection;
        private System.Windows.Forms.DateTimePicker dateTimePickerStart;
        private System.Windows.Forms.DateTimePicker dateTimePickerEnd;
        private System.Windows.Forms.Button buttonLoadData;
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.GroupBox groupBoxConditions;
        private System.Windows.Forms.DataGridView conditionsDGV;
        private System.Windows.Forms.Button buttonAddCondition;
        private System.Windows.Forms.Button buttonDeleteCondition;
        private System.Windows.Forms.Label labelStart;
        private System.Windows.Forms.Label labelEnd;
        private System.Windows.Forms.Panel panelConnection;
        private System.Windows.Forms.Label labelHost;
        private System.Windows.Forms.TextBox textBoxHost;
        private System.Windows.Forms.Label labelPort;
        private System.Windows.Forms.TextBox textBoxPort;
        private System.Windows.Forms.Label labelUser;
        private System.Windows.Forms.TextBox textBoxUser;
        private System.Windows.Forms.Label labelPassword;
        private System.Windows.Forms.TextBox textBoxPassword;
        private System.Windows.Forms.Label labelDatabase;
        private System.Windows.Forms.TextBox textBoxDatabase;
        private System.Windows.Forms.Button buttonSaveConditions;
        private System.Windows.Forms.Button buttonLoadConditions;
    }
}