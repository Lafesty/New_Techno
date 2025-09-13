namespace New_Technologies
{
    partial class History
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(History));
            this.cmbSuccessFilter = new System.Windows.Forms.ComboBox();
            this.txtFilterLogin = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.rbSortDesc = new System.Windows.Forms.RadioButton();
            this.rbSortAsc = new System.Windows.Forms.RadioButton();
            this.button1 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblRecordCount = new System.Windows.Forms.Label();
            this.btnClearFilters = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmbSuccessFilter
            // 
            this.cmbSuccessFilter.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 9.75F);
            this.cmbSuccessFilter.FormattingEnabled = true;
            this.cmbSuccessFilter.Items.AddRange(new object[] {
            "Успешно",
            "Ошибка"});
            this.cmbSuccessFilter.Location = new System.Drawing.Point(195, 45);
            this.cmbSuccessFilter.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbSuccessFilter.Name = "cmbSuccessFilter";
            this.cmbSuccessFilter.Size = new System.Drawing.Size(136, 24);
            this.cmbSuccessFilter.TabIndex = 14;
            this.cmbSuccessFilter.SelectedIndexChanged += new System.EventHandler(this.cmbSuccessFilter_SelectedIndexChanged);
            // 
            // txtFilterLogin
            // 
            this.txtFilterLogin.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 9.75F);
            this.txtFilterLogin.Location = new System.Drawing.Point(12, 45);
            this.txtFilterLogin.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtFilterLogin.Name = "txtFilterLogin";
            this.txtFilterLogin.Size = new System.Drawing.Size(146, 23);
            this.txtFilterLogin.TabIndex = 13;
            this.txtFilterLogin.TextChanged += new System.EventHandler(this.txtFilterLogin_TextChanged);
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Font = new System.Drawing.Font("Constantia", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.dataGridView1.Location = new System.Drawing.Point(12, 165);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(715, 313);
            this.dataGridView1.TabIndex = 12;
            // 
            // rbSortDesc
            // 
            this.rbSortDesc.AutoSize = true;
            this.rbSortDesc.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 9.75F);
            this.rbSortDesc.Location = new System.Drawing.Point(22, 75);
            this.rbSortDesc.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.rbSortDesc.Name = "rbSortDesc";
            this.rbSortDesc.Size = new System.Drawing.Size(94, 20);
            this.rbSortDesc.TabIndex = 4;
            this.rbSortDesc.TabStop = true;
            this.rbSortDesc.Text = "По убыванию";
            this.rbSortDesc.UseVisualStyleBackColor = true;
            this.rbSortDesc.CheckedChanged += new System.EventHandler(this.rbSortDesc_CheckedChanged);
            // 
            // rbSortAsc
            // 
            this.rbSortAsc.AutoSize = true;
            this.rbSortAsc.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 9.75F);
            this.rbSortAsc.Location = new System.Drawing.Point(22, 30);
            this.rbSortAsc.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.rbSortAsc.Name = "rbSortAsc";
            this.rbSortAsc.Size = new System.Drawing.Size(107, 20);
            this.rbSortAsc.TabIndex = 3;
            this.rbSortAsc.TabStop = true;
            this.rbSortAsc.Text = "По возрастанию";
            this.rbSortAsc.UseVisualStyleBackColor = true;
            this.rbSortAsc.CheckedChanged += new System.EventHandler(this.rbSortAsc_CheckedChanged);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(220)))), ((int)(((byte)(250)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 9.75F);
            this.button1.ForeColor = System.Drawing.Color.Black;
            this.button1.Location = new System.Drawing.Point(635, 45);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(92, 59);
            this.button1.TabIndex = 21;
            this.button1.Text = "Выход";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 9.75F);
            this.label2.Location = new System.Drawing.Point(192, 15);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(103, 16);
            this.label2.TabIndex = 20;
            this.label2.Text = "Фильтр результата";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 9.75F);
            this.label1.Location = new System.Drawing.Point(12, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 16);
            this.label1.TabIndex = 19;
            this.label1.Text = "Фильтр логина";
            // 
            // lblRecordCount
            // 
            this.lblRecordCount.AutoSize = true;
            this.lblRecordCount.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 9.75F);
            this.lblRecordCount.Location = new System.Drawing.Point(15, 134);
            this.lblRecordCount.Name = "lblRecordCount";
            this.lblRecordCount.Size = new System.Drawing.Size(0, 16);
            this.lblRecordCount.TabIndex = 18;
            // 
            // btnClearFilters
            // 
            this.btnClearFilters.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(72)))), ((int)(((byte)(130)))));
            this.btnClearFilters.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearFilters.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 9.75F);
            this.btnClearFilters.ForeColor = System.Drawing.Color.White;
            this.btnClearFilters.Location = new System.Drawing.Point(195, 85);
            this.btnClearFilters.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnClearFilters.Name = "btnClearFilters";
            this.btnClearFilters.Size = new System.Drawing.Size(136, 31);
            this.btnClearFilters.TabIndex = 17;
            this.btnClearFilters.Text = "Сбросить";
            this.btnClearFilters.UseVisualStyleBackColor = false;
            this.btnClearFilters.Click += new System.EventHandler(this.btnClearFilters_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(72)))), ((int)(((byte)(130)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 9.75F);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(12, 83);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(146, 33);
            this.btnRefresh.TabIndex = 16;
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(220)))), ((int)(((byte)(250)))));
            this.groupBox1.Controls.Add(this.rbSortDesc);
            this.groupBox1.Controls.Add(this.rbSortAsc);
            this.groupBox1.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 9.75F);
            this.groupBox1.Location = new System.Drawing.Point(366, 9);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Size = new System.Drawing.Size(225, 119);
            this.groupBox1.TabIndex = 15;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Сортировка";
            // 
            // History
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(752, 502);
            this.Controls.Add(this.cmbSuccessFilter);
            this.Controls.Add(this.txtFilterLogin);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblRecordCount);
            this.Controls.Add(this.btnClearFilters);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.groupBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "History";
            this.Text = "LoginHistory";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbSuccessFilter;
        private System.Windows.Forms.TextBox txtFilterLogin;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.RadioButton rbSortDesc;
        private System.Windows.Forms.RadioButton rbSortAsc;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblRecordCount;
        private System.Windows.Forms.Button btnClearFilters;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}