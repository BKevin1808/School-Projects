namespace ManagementVerein
{
    partial class FormSearch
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
            this.components = new System.ComponentModel.Container();
            this.DataGridSearch = new System.Windows.Forms.DataGridView();
            this.Ort = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PLZ = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProgrammierSprache = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Title_DeleteByID = new ReaLTaiizor.Controls.DungeonHeaderLabel();
            this.panel2 = new ReaLTaiizor.Controls.Panel();
            this.TopDockCreateTime = new ReaLTaiizor.Controls.DungeonHeaderLabel();
            this.TopDockCreateCategory = new ReaLTaiizor.Controls.DungeonHeaderLabel();
            this.FlowLayoutPanelForm = new System.Windows.Forms.FlowLayoutPanel();
            this.Label_MID_Robotik = new ReaLTaiizor.Controls.DungeonHeaderLabel();
            this.TB_MID = new ReaLTaiizor.Controls.SmallTextBox();
            this.CB_Mitglieder = new ReaLTaiizor.Controls.PoisonComboBox();
            this.dungeonHeaderLabel1 = new ReaLTaiizor.Controls.DungeonHeaderLabel();
            this.Updater = new System.Windows.Forms.Timer(this.components);
            this.softwareentwicklungBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.robotikBindingSource = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.DataGridSearch)).BeginInit();
            this.panel2.SuspendLayout();
            this.FlowLayoutPanelForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.softwareentwicklungBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.robotikBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // DataGridSearch
            // 
            this.DataGridSearch.AllowUserToOrderColumns = true;
            this.DataGridSearch.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.DataGridSearch.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.RaisedHorizontal;
            this.DataGridSearch.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridSearch.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Ort,
            this.PLZ,
            this.ProgrammierSprache});
            this.DataGridSearch.Location = new System.Drawing.Point(257, 101);
            this.DataGridSearch.Name = "DataGridSearch";
            this.DataGridSearch.RowHeadersWidth = 62;
            this.DataGridSearch.RowTemplate.Height = 28;
            this.DataGridSearch.Size = new System.Drawing.Size(1246, 749);
            this.DataGridSearch.TabIndex = 13;
            // 
            // Ort
            // 
            this.Ort.DataPropertyName = "Ort";
            this.Ort.HeaderText = "Ort";
            this.Ort.MinimumWidth = 8;
            this.Ort.Name = "Ort";
            this.Ort.Width = 150;
            // 
            // PLZ
            // 
            this.PLZ.DataPropertyName = "PLZ";
            this.PLZ.HeaderText = "PLZ";
            this.PLZ.MinimumWidth = 8;
            this.PLZ.Name = "PLZ";
            this.PLZ.Width = 150;
            // 
            // ProgrammierSprache
            // 
            this.ProgrammierSprache.DataPropertyName = "ProgrammierSprache";
            this.ProgrammierSprache.HeaderText = "ProgrammierSprache";
            this.ProgrammierSprache.MinimumWidth = 8;
            this.ProgrammierSprache.Name = "ProgrammierSprache";
            this.ProgrammierSprache.Width = 150;
            // 
            // Title_DeleteByID
            // 
            this.Title_DeleteByID.AutoSize = true;
            this.Title_DeleteByID.BackColor = System.Drawing.Color.Transparent;
            this.Title_DeleteByID.Font = new System.Drawing.Font("Sk-Modernist Bold", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Title_DeleteByID.ForeColor = System.Drawing.Color.DimGray;
            this.Title_DeleteByID.Location = new System.Drawing.Point(31, 101);
            this.Title_DeleteByID.Name = "Title_DeleteByID";
            this.Title_DeleteByID.Size = new System.Drawing.Size(180, 34);
            this.Title_DeleteByID.TabIndex = 14;
            this.Title_DeleteByID.Text = "Search by ID";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel2.Controls.Add(this.TopDockCreateTime);
            this.panel2.Controls.Add(this.TopDockCreateCategory);
            this.panel2.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(41)))), ((int)(((byte)(50)))));
            this.panel2.Location = new System.Drawing.Point(-5, 1);
            this.panel2.Name = "panel2";
            this.panel2.Padding = new System.Windows.Forms.Padding(5);
            this.panel2.Size = new System.Drawing.Size(2570, 40);
            this.panel2.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.panel2.TabIndex = 15;
            this.panel2.Text = "DockedTopCreate";
            // 
            // TopDockCreateTime
            // 
            this.TopDockCreateTime.AutoSize = true;
            this.TopDockCreateTime.BackColor = System.Drawing.Color.Transparent;
            this.TopDockCreateTime.Font = new System.Drawing.Font("Sk-Modernist Bold", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TopDockCreateTime.ForeColor = System.Drawing.Color.DimGray;
            this.TopDockCreateTime.Location = new System.Drawing.Point(1238, 1);
            this.TopDockCreateTime.Name = "TopDockCreateTime";
            this.TopDockCreateTime.Size = new System.Drawing.Size(93, 34);
            this.TopDockCreateTime.TabIndex = 4;
            this.TopDockCreateTime.Text = "{time}";
            // 
            // TopDockCreateCategory
            // 
            this.TopDockCreateCategory.AutoSize = true;
            this.TopDockCreateCategory.BackColor = System.Drawing.Color.Transparent;
            this.TopDockCreateCategory.Font = new System.Drawing.Font("Sk-Modernist Bold", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TopDockCreateCategory.ForeColor = System.Drawing.Color.DimGray;
            this.TopDockCreateCategory.Location = new System.Drawing.Point(8, 0);
            this.TopDockCreateCategory.Name = "TopDockCreateCategory";
            this.TopDockCreateCategory.Size = new System.Drawing.Size(109, 34);
            this.TopDockCreateCategory.TabIndex = 3;
            this.TopDockCreateCategory.Text = "Search";
            // 
            // FlowLayoutPanelForm
            // 
            this.FlowLayoutPanelForm.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.FlowLayoutPanelForm.BackColor = System.Drawing.Color.White;
            this.FlowLayoutPanelForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.FlowLayoutPanelForm.CausesValidation = false;
            this.FlowLayoutPanelForm.Controls.Add(this.Label_MID_Robotik);
            this.FlowLayoutPanelForm.Controls.Add(this.TB_MID);
            this.FlowLayoutPanelForm.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.FlowLayoutPanelForm.Location = new System.Drawing.Point(27, 156);
            this.FlowLayoutPanelForm.Name = "FlowLayoutPanelForm";
            this.FlowLayoutPanelForm.Size = new System.Drawing.Size(190, 95);
            this.FlowLayoutPanelForm.TabIndex = 16;
            // 
            // Label_MID_Robotik
            // 
            this.Label_MID_Robotik.AutoSize = true;
            this.Label_MID_Robotik.BackColor = System.Drawing.Color.Transparent;
            this.Label_MID_Robotik.Font = new System.Drawing.Font("Sk-Modernist", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label_MID_Robotik.ForeColor = System.Drawing.Color.DimGray;
            this.Label_MID_Robotik.Location = new System.Drawing.Point(20, 10);
            this.Label_MID_Robotik.Margin = new System.Windows.Forms.Padding(20, 10, 0, 0);
            this.Label_MID_Robotik.Name = "Label_MID_Robotik";
            this.Label_MID_Robotik.Size = new System.Drawing.Size(147, 26);
            this.Label_MID_Robotik.TabIndex = 5;
            this.Label_MID_Robotik.Text = "Mitarbeiter ID";
            // 
            // TB_MID
            // 
            this.TB_MID.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.TB_MID.BackColor = System.Drawing.Color.Transparent;
            this.TB_MID.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.TB_MID.CustomBGColor = System.Drawing.Color.White;
            this.TB_MID.Font = new System.Drawing.Font("Sk-Modernist", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TB_MID.ForeColor = System.Drawing.Color.DimGray;
            this.TB_MID.Location = new System.Drawing.Point(12, 42);
            this.TB_MID.Margin = new System.Windows.Forms.Padding(12, 6, 0, 0);
            this.TB_MID.MaxLength = 32767;
            this.TB_MID.Multiline = false;
            this.TB_MID.Name = "TB_MID";
            this.TB_MID.ReadOnly = false;
            this.TB_MID.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.TB_MID.Size = new System.Drawing.Size(166, 37);
            this.TB_MID.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.TB_MID.TabIndex = 11;
            this.TB_MID.TextAlignment = System.Windows.Forms.HorizontalAlignment.Left;
            this.TB_MID.UseSystemPasswordChar = false;
            this.TB_MID.TextChanged += new System.EventHandler(this.TB_MID_TextChanged);
            // 
            // CB_Mitglieder
            // 
            this.CB_Mitglieder.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.CB_Mitglieder.FormattingEnabled = true;
            this.CB_Mitglieder.ItemHeight = 23;
            this.CB_Mitglieder.Items.AddRange(new object[] {
            "Robotik",
            "Softwareentwicklung"});
            this.CB_Mitglieder.Location = new System.Drawing.Point(27, 320);
            this.CB_Mitglieder.Name = "CB_Mitglieder";
            this.CB_Mitglieder.Size = new System.Drawing.Size(190, 29);
            this.CB_Mitglieder.TabIndex = 14;
            this.CB_Mitglieder.UseSelectable = true;
            this.CB_Mitglieder.SelectedIndexChanged += new System.EventHandler(this.CB_Mitglieder_SelectedIndexChanged);
            // 
            // dungeonHeaderLabel1
            // 
            this.dungeonHeaderLabel1.AutoSize = true;
            this.dungeonHeaderLabel1.BackColor = System.Drawing.Color.Transparent;
            this.dungeonHeaderLabel1.Font = new System.Drawing.Font("Sk-Modernist Bold", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dungeonHeaderLabel1.ForeColor = System.Drawing.Color.DimGray;
            this.dungeonHeaderLabel1.Location = new System.Drawing.Point(47, 270);
            this.dungeonHeaderLabel1.Name = "dungeonHeaderLabel1";
            this.dungeonHeaderLabel1.Size = new System.Drawing.Size(139, 34);
            this.dungeonHeaderLabel1.TabIndex = 17;
            this.dungeonHeaderLabel1.Text = "Abteilung";
            // 
            // Updater
            // 
            this.Updater.Enabled = true;
            this.Updater.Interval = 40;
            this.Updater.Tick += new System.EventHandler(this.Updater_Tick);
            // 
            // softwareentwicklungBindingSource
            // 
            this.softwareentwicklungBindingSource.DataSource = typeof(ManagementVerein.Classes.Verwaltung.Softwareentwicklung);
            // 
            // robotikBindingSource
            // 
            this.robotikBindingSource.DataSource = typeof(ManagementVerein.Classes.Robotik);
            // 
            // FormSearch
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1515, 950);
            this.Controls.Add(this.dungeonHeaderLabel1);
            this.Controls.Add(this.CB_Mitglieder);
            this.Controls.Add(this.FlowLayoutPanelForm);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.Title_DeleteByID);
            this.Controls.Add(this.DataGridSearch);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormSearch";
            this.Text = "FormSearch";
            this.Load += new System.EventHandler(this.FormSearch_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DataGridSearch)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.FlowLayoutPanelForm.ResumeLayout(false);
            this.FlowLayoutPanelForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.softwareentwicklungBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.robotikBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView DataGridSearch;
        private ReaLTaiizor.Controls.DungeonHeaderLabel Title_DeleteByID;
        private ReaLTaiizor.Controls.Panel panel2;
        private ReaLTaiizor.Controls.DungeonHeaderLabel TopDockCreateTime;
        private ReaLTaiizor.Controls.DungeonHeaderLabel TopDockCreateCategory;
        private System.Windows.Forms.FlowLayoutPanel FlowLayoutPanelForm;
        private ReaLTaiizor.Controls.DungeonHeaderLabel Label_MID_Robotik;
        private ReaLTaiizor.Controls.SmallTextBox TB_MID;
        private ReaLTaiizor.Controls.PoisonComboBox CB_Mitglieder;
        private ReaLTaiizor.Controls.DungeonHeaderLabel dungeonHeaderLabel1;
        private System.Windows.Forms.Timer Updater;
        private System.Windows.Forms.DataGridViewTextBoxColumn Ort;
        private System.Windows.Forms.DataGridViewTextBoxColumn PLZ;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProgrammierSprache;
        private System.Windows.Forms.BindingSource softwareentwicklungBindingSource;
        private System.Windows.Forms.BindingSource robotikBindingSource;
    }
}