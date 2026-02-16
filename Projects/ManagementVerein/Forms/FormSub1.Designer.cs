namespace ManagementVerein
{
    partial class FormSub1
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
            this.panel2 = new ReaLTaiizor.Controls.Panel();
            this.TopDockCreateTime = new ReaLTaiizor.Controls.DungeonHeaderLabel();
            this.TopDockCreateCategory = new ReaLTaiizor.Controls.DungeonHeaderLabel();
            this.FlowLayoutPanelForm = new System.Windows.Forms.FlowLayoutPanel();
            this.Label_MID_Robotik = new ReaLTaiizor.Controls.DungeonHeaderLabel();
            this.Label_P1 = new ReaLTaiizor.Controls.DungeonHeaderLabel();
            this.TB_MID = new ReaLTaiizor.Controls.SmallTextBox();
            this.Title_DeleteByID = new ReaLTaiizor.Controls.DungeonHeaderLabel();
            this.dungeonHeaderLabel2 = new ReaLTaiizor.Controls.DungeonHeaderLabel();
            this.DataGridDelete = new System.Windows.Forms.DataGridView();
            this.Ort = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PLZ = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PSprache = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dungeonHeaderLabel3 = new ReaLTaiizor.Controls.DungeonHeaderLabel();
            this.BtnSubmitDeleteForm = new ReaLTaiizor.Controls.AloneButton();
            this.CB_Mitglieder = new ReaLTaiizor.Controls.PoisonComboBox();
            this.Updater = new System.Windows.Forms.Timer(this.components);
            this.robotikBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.softwareentwicklungBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.panel2.SuspendLayout();
            this.FlowLayoutPanelForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridDelete)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.robotikBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.softwareentwicklungBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel2.Controls.Add(this.TopDockCreateTime);
            this.panel2.Controls.Add(this.TopDockCreateCategory);
            this.panel2.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(41)))), ((int)(((byte)(50)))));
            this.panel2.Location = new System.Drawing.Point(-5, 0);
            this.panel2.Name = "panel2";
            this.panel2.Padding = new System.Windows.Forms.Padding(5);
            this.panel2.Size = new System.Drawing.Size(2570, 40);
            this.panel2.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.panel2.TabIndex = 5;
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
            this.TopDockCreateCategory.Size = new System.Drawing.Size(101, 34);
            this.TopDockCreateCategory.TabIndex = 3;
            this.TopDockCreateCategory.Text = "Delete";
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
            this.FlowLayoutPanelForm.Controls.Add(this.Label_P1);
            this.FlowLayoutPanelForm.Controls.Add(this.TB_MID);
            this.FlowLayoutPanelForm.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.FlowLayoutPanelForm.Location = new System.Drawing.Point(65, 189);
            this.FlowLayoutPanelForm.Name = "FlowLayoutPanelForm";
            this.FlowLayoutPanelForm.Size = new System.Drawing.Size(407, 51);
            this.FlowLayoutPanelForm.TabIndex = 11;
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
            // Label_P1
            // 
            this.Label_P1.AutoSize = true;
            this.Label_P1.BackColor = System.Drawing.Color.Transparent;
            this.Label_P1.Font = new System.Drawing.Font("Sk-Modernist", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label_P1.ForeColor = System.Drawing.Color.DimGray;
            this.Label_P1.Location = new System.Drawing.Point(177, 10);
            this.Label_P1.Margin = new System.Windows.Forms.Padding(10, 10, 3, 0);
            this.Label_P1.Name = "Label_P1";
            this.Label_P1.Size = new System.Drawing.Size(25, 26);
            this.Label_P1.TabIndex = 12;
            this.Label_P1.Text = "=";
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
            this.TB_MID.Location = new System.Drawing.Point(217, 6);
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
            // Title_DeleteByID
            // 
            this.Title_DeleteByID.AutoSize = true;
            this.Title_DeleteByID.BackColor = System.Drawing.Color.Transparent;
            this.Title_DeleteByID.Font = new System.Drawing.Font("Sk-Modernist Bold", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Title_DeleteByID.ForeColor = System.Drawing.Color.DimGray;
            this.Title_DeleteByID.Location = new System.Drawing.Point(59, 137);
            this.Title_DeleteByID.Name = "Title_DeleteByID";
            this.Title_DeleteByID.Size = new System.Drawing.Size(242, 34);
            this.Title_DeleteByID.TabIndex = 5;
            this.Title_DeleteByID.Text = "Delete Row by ID:";
            // 
            // dungeonHeaderLabel2
            // 
            this.dungeonHeaderLabel2.AutoSize = true;
            this.dungeonHeaderLabel2.BackColor = System.Drawing.Color.Transparent;
            this.dungeonHeaderLabel2.Font = new System.Drawing.Font("Sk-Modernist", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dungeonHeaderLabel2.ForeColor = System.Drawing.Color.DimGray;
            this.dungeonHeaderLabel2.Location = new System.Drawing.Point(478, 189);
            this.dungeonHeaderLabel2.Name = "dungeonHeaderLabel2";
            this.dungeonHeaderLabel2.Size = new System.Drawing.Size(555, 24);
            this.dungeonHeaderLabel2.TabIndex = 12;
            this.dungeonHeaderLabel2.Text = "* wenn du deine Anfrage abschickst, gibt es kein zurück mehr.";
            // 
            // DataGridDelete
            // 
            this.DataGridDelete.AllowUserToOrderColumns = true;
            this.DataGridDelete.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.DataGridDelete.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.RaisedHorizontal;
            this.DataGridDelete.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridDelete.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Ort,
            this.PLZ,
            this.PSprache});
            this.DataGridDelete.Location = new System.Drawing.Point(65, 409);
            this.DataGridDelete.Name = "DataGridDelete";
            this.DataGridDelete.RowHeadersWidth = 62;
            this.DataGridDelete.RowTemplate.Height = 28;
            this.DataGridDelete.Size = new System.Drawing.Size(1375, 200);
            this.DataGridDelete.TabIndex = 14;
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
            // PSprache
            // 
            this.PSprache.DataPropertyName = "ProgrammierSprache";
            this.PSprache.HeaderText = "PSprache";
            this.PSprache.MinimumWidth = 8;
            this.PSprache.Name = "PSprache";
            this.PSprache.Width = 150;
            // 
            // dungeonHeaderLabel3
            // 
            this.dungeonHeaderLabel3.AutoSize = true;
            this.dungeonHeaderLabel3.BackColor = System.Drawing.Color.Transparent;
            this.dungeonHeaderLabel3.Font = new System.Drawing.Font("Sk-Modernist Bold", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dungeonHeaderLabel3.ForeColor = System.Drawing.Color.DimGray;
            this.dungeonHeaderLabel3.Location = new System.Drawing.Point(59, 362);
            this.dungeonHeaderLabel3.Name = "dungeonHeaderLabel3";
            this.dungeonHeaderLabel3.Size = new System.Drawing.Size(182, 34);
            this.dungeonHeaderLabel3.TabIndex = 15;
            this.dungeonHeaderLabel3.Text = "Deleted Row";
            // 
            // BtnSubmitDeleteForm
            // 
            this.BtnSubmitDeleteForm.BackColor = System.Drawing.Color.Transparent;
            this.BtnSubmitDeleteForm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnSubmitDeleteForm.EnabledCalc = true;
            this.BtnSubmitDeleteForm.Font = new System.Drawing.Font("Sk-Modernist", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnSubmitDeleteForm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(133)))), ((int)(((byte)(142)))));
            this.BtnSubmitDeleteForm.Location = new System.Drawing.Point(65, 262);
            this.BtnSubmitDeleteForm.Name = "BtnSubmitDeleteForm";
            this.BtnSubmitDeleteForm.Size = new System.Drawing.Size(195, 40);
            this.BtnSubmitDeleteForm.TabIndex = 16;
            this.BtnSubmitDeleteForm.Text = "Submit";
            this.BtnSubmitDeleteForm.Click += new ReaLTaiizor.Controls.AloneButton.ClickEventHandler(this.BtnSubmitDeleteForm_Click);
            // 
            // CB_Mitglieder
            // 
            this.CB_Mitglieder.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.CB_Mitglieder.FormattingEnabled = true;
            this.CB_Mitglieder.ItemHeight = 23;
            this.CB_Mitglieder.Items.AddRange(new object[] {
            "Robotik",
            "Softwareentwicklung"});
            this.CB_Mitglieder.Location = new System.Drawing.Point(307, 142);
            this.CB_Mitglieder.Name = "CB_Mitglieder";
            this.CB_Mitglieder.Size = new System.Drawing.Size(236, 29);
            this.CB_Mitglieder.TabIndex = 13;
            this.CB_Mitglieder.UseSelectable = true;
            this.CB_Mitglieder.SelectedValueChanged += new System.EventHandler(this.CB_Mitglieder_SelectedValueChanged);
            // 
            // Updater
            // 
            this.Updater.Enabled = true;
            this.Updater.Interval = 40;
            this.Updater.Tick += new System.EventHandler(this.Updater_Tick);
            // 
            // robotikBindingSource
            // 
            this.robotikBindingSource.DataSource = typeof(ManagementVerein.Classes.Robotik);
            // 
            // softwareentwicklungBindingSource
            // 
            this.softwareentwicklungBindingSource.DataSource = typeof(ManagementVerein.Classes.Verwaltung.Softwareentwicklung);
            // 
            // FormSub1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1515, 950);
            this.Controls.Add(this.BtnSubmitDeleteForm);
            this.Controls.Add(this.dungeonHeaderLabel3);
            this.Controls.Add(this.DataGridDelete);
            this.Controls.Add(this.CB_Mitglieder);
            this.Controls.Add(this.dungeonHeaderLabel2);
            this.Controls.Add(this.Title_DeleteByID);
            this.Controls.Add(this.FlowLayoutPanelForm);
            this.Controls.Add(this.panel2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximumSize = new System.Drawing.Size(2560, 1528);
            this.Name = "FormSub1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormSub1";
            this.TransparencyKey = System.Drawing.Color.Fuchsia;
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.FlowLayoutPanelForm.ResumeLayout(false);
            this.FlowLayoutPanelForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridDelete)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.robotikBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.softwareentwicklungBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ReaLTaiizor.Controls.Panel panel2;
        private ReaLTaiizor.Controls.DungeonHeaderLabel TopDockCreateTime;
        private ReaLTaiizor.Controls.DungeonHeaderLabel TopDockCreateCategory;
        private System.Windows.Forms.FlowLayoutPanel FlowLayoutPanelForm;
        private ReaLTaiizor.Controls.DungeonHeaderLabel Label_MID_Robotik;
        private ReaLTaiizor.Controls.DungeonHeaderLabel Label_P1;
        private ReaLTaiizor.Controls.SmallTextBox TB_MID;
        private ReaLTaiizor.Controls.DungeonHeaderLabel Title_DeleteByID;
        private ReaLTaiizor.Controls.DungeonHeaderLabel dungeonHeaderLabel2;
        private System.Windows.Forms.DataGridView DataGridDelete;
        private ReaLTaiizor.Controls.DungeonHeaderLabel dungeonHeaderLabel3;
        private ReaLTaiizor.Controls.AloneButton BtnSubmitDeleteForm;
        private ReaLTaiizor.Controls.PoisonComboBox CB_Mitglieder;
        private System.Windows.Forms.DataGridViewTextBoxColumn Ort;
        private System.Windows.Forms.DataGridViewTextBoxColumn PLZ;
        private System.Windows.Forms.DataGridViewTextBoxColumn PSprache;
        private System.Windows.Forms.Timer Updater;
        private System.Windows.Forms.BindingSource robotikBindingSource;
        private System.Windows.Forms.BindingSource softwareentwicklungBindingSource;
    }
}