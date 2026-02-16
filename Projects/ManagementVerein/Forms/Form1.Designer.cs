namespace ManagementVerein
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.panel1 = new System.Windows.Forms.Panel();
            this.Title = new System.Windows.Forms.Label();
            this.BtnHam = new System.Windows.Forms.PictureBox();
            this.Sidebar = new System.Windows.Forms.FlowLayoutPanel();
            this.pnHome = new System.Windows.Forms.Panel();
            this.BtnHome = new System.Windows.Forms.Button();
            this.pnSearch = new System.Windows.Forms.Panel();
            this.BtnSearch = new System.Windows.Forms.Button();
            this.menuContainer = new System.Windows.Forms.FlowLayoutPanel();
            this.pnManage = new System.Windows.Forms.Panel();
            this.BtnManage = new System.Windows.Forms.Button();
            this.pnDelete = new System.Windows.Forms.Panel();
            this.BtnDelete = new System.Windows.Forms.Button();
            this.pnCreate = new System.Windows.Forms.Panel();
            this.BtnCreate = new System.Windows.Forms.Button();
            this.menuTransition = new System.Windows.Forms.Timer(this.components);
            this.sidebarTransition = new System.Windows.Forms.Timer(this.components);
            this.foreverClose1 = new ReaLTaiizor.Controls.ForeverClose();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.BtnHam)).BeginInit();
            this.Sidebar.SuspendLayout();
            this.pnHome.SuspendLayout();
            this.pnSearch.SuspendLayout();
            this.menuContainer.SuspendLayout();
            this.pnManage.SuspendLayout();
            this.pnDelete.SuspendLayout();
            this.pnCreate.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.foreverClose1);
            this.panel1.Controls.Add(this.Title);
            this.panel1.Controls.Add(this.BtnHam);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1599, 45);
            this.panel1.TabIndex = 0;
            this.panel1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseDown);
            // 
            // Title
            // 
            this.Title.AutoSize = true;
            this.Title.Font = new System.Drawing.Font("PT Sans", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Title.Location = new System.Drawing.Point(43, 5);
            this.Title.Name = "Title";
            this.Title.Size = new System.Drawing.Size(229, 31);
            this.Title.TabIndex = 2;
            this.Title.Text = "Mitgliederverwaltung";
            // 
            // BtnHam
            // 
            this.BtnHam.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BtnHam.Image = ((System.Drawing.Image)(resources.GetObject("BtnHam.Image")));
            this.BtnHam.Location = new System.Drawing.Point(5, 5);
            this.BtnHam.Name = "BtnHam";
            this.BtnHam.Size = new System.Drawing.Size(39, 31);
            this.BtnHam.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.BtnHam.TabIndex = 1;
            this.BtnHam.TabStop = false;
            this.BtnHam.Click += new System.EventHandler(this.BtnHam_Click);
            // 
            // Sidebar
            // 
            this.Sidebar.BackColor = System.Drawing.Color.White;
            this.Sidebar.Controls.Add(this.pnHome);
            this.Sidebar.Controls.Add(this.pnSearch);
            this.Sidebar.Controls.Add(this.menuContainer);
            this.Sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.Sidebar.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.Sidebar.Location = new System.Drawing.Point(0, 45);
            this.Sidebar.Name = "Sidebar";
            this.Sidebar.Size = new System.Drawing.Size(320, 954);
            this.Sidebar.TabIndex = 1;
            // 
            // pnHome
            // 
            this.pnHome.BackColor = System.Drawing.Color.White;
            this.pnHome.Controls.Add(this.BtnHome);
            this.pnHome.Location = new System.Drawing.Point(0, 0);
            this.pnHome.Margin = new System.Windows.Forms.Padding(0);
            this.pnHome.Name = "pnHome";
            this.pnHome.Size = new System.Drawing.Size(326, 74);
            this.pnHome.TabIndex = 10;
            // 
            // BtnHome
            // 
            this.BtnHome.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BtnHome.Font = new System.Drawing.Font("PT Sans", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnHome.Image = ((System.Drawing.Image)(resources.GetObject("BtnHome.Image")));
            this.BtnHome.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnHome.Location = new System.Drawing.Point(-1, -1);
            this.BtnHome.Name = "BtnHome";
            this.BtnHome.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.BtnHome.Size = new System.Drawing.Size(328, 76);
            this.BtnHome.TabIndex = 2;
            this.BtnHome.Text = "     Home";
            this.BtnHome.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.BtnHome.UseVisualStyleBackColor = true;
            this.BtnHome.Click += new System.EventHandler(this.BtnHome_Click);
            // 
            // pnSearch
            // 
            this.pnSearch.BackColor = System.Drawing.Color.White;
            this.pnSearch.Controls.Add(this.BtnSearch);
            this.pnSearch.Location = new System.Drawing.Point(0, 74);
            this.pnSearch.Margin = new System.Windows.Forms.Padding(0);
            this.pnSearch.Name = "pnSearch";
            this.pnSearch.Size = new System.Drawing.Size(326, 74);
            this.pnSearch.TabIndex = 10;
            // 
            // BtnSearch
            // 
            this.BtnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BtnSearch.Font = new System.Drawing.Font("PT Sans", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnSearch.Image = ((System.Drawing.Image)(resources.GetObject("BtnSearch.Image")));
            this.BtnSearch.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnSearch.Location = new System.Drawing.Point(-1, -1);
            this.BtnSearch.Name = "BtnSearch";
            this.BtnSearch.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.BtnSearch.Size = new System.Drawing.Size(328, 76);
            this.BtnSearch.TabIndex = 2;
            this.BtnSearch.Text = "     Search";
            this.BtnSearch.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.BtnSearch.UseVisualStyleBackColor = true;
            this.BtnSearch.Click += new System.EventHandler(this.BtnSearch_Click);
            // 
            // menuContainer
            // 
            this.menuContainer.BackColor = System.Drawing.Color.WhiteSmoke;
            this.menuContainer.Controls.Add(this.pnManage);
            this.menuContainer.Controls.Add(this.pnDelete);
            this.menuContainer.Controls.Add(this.pnCreate);
            this.menuContainer.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.menuContainer.Location = new System.Drawing.Point(3, 151);
            this.menuContainer.Margin = new System.Windows.Forms.Padding(3, 3, 3, 10);
            this.menuContainer.Name = "menuContainer";
            this.menuContainer.Size = new System.Drawing.Size(327, 70);
            this.menuContainer.TabIndex = 5;
            // 
            // pnManage
            // 
            this.pnManage.BackColor = System.Drawing.Color.White;
            this.pnManage.Controls.Add(this.BtnManage);
            this.pnManage.Location = new System.Drawing.Point(0, 0);
            this.pnManage.Margin = new System.Windows.Forms.Padding(0);
            this.pnManage.Name = "pnManage";
            this.pnManage.Size = new System.Drawing.Size(326, 74);
            this.pnManage.TabIndex = 9;
            // 
            // BtnManage
            // 
            this.BtnManage.BackColor = System.Drawing.Color.White;
            this.BtnManage.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BtnManage.Font = new System.Drawing.Font("PT Sans", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnManage.Image = ((System.Drawing.Image)(resources.GetObject("BtnManage.Image")));
            this.BtnManage.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnManage.Location = new System.Drawing.Point(-2, -2);
            this.BtnManage.Name = "BtnManage";
            this.BtnManage.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.BtnManage.Size = new System.Drawing.Size(328, 77);
            this.BtnManage.TabIndex = 2;
            this.BtnManage.Text = "     Manage";
            this.BtnManage.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.BtnManage.UseVisualStyleBackColor = false;
            this.BtnManage.Click += new System.EventHandler(this.BtnManage_Click);
            // 
            // pnDelete
            // 
            this.pnDelete.BackColor = System.Drawing.Color.White;
            this.pnDelete.Controls.Add(this.BtnDelete);
            this.pnDelete.Location = new System.Drawing.Point(0, 74);
            this.pnDelete.Margin = new System.Windows.Forms.Padding(0);
            this.pnDelete.Name = "pnDelete";
            this.pnDelete.Size = new System.Drawing.Size(326, 74);
            this.pnDelete.TabIndex = 8;
            // 
            // BtnDelete
            // 
            this.BtnDelete.BackColor = System.Drawing.Color.WhiteSmoke;
            this.BtnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BtnDelete.Font = new System.Drawing.Font("PT Sans", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnDelete.Image = ((System.Drawing.Image)(resources.GetObject("BtnDelete.Image")));
            this.BtnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnDelete.Location = new System.Drawing.Point(-1, -4);
            this.BtnDelete.Name = "BtnDelete";
            this.BtnDelete.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.BtnDelete.Size = new System.Drawing.Size(319, 79);
            this.BtnDelete.TabIndex = 2;
            this.BtnDelete.Text = "     Delete";
            this.BtnDelete.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.BtnDelete.UseVisualStyleBackColor = false;
            this.BtnDelete.Click += new System.EventHandler(this.BtnDelete_Click);
            // 
            // pnCreate
            // 
            this.pnCreate.BackColor = System.Drawing.Color.White;
            this.pnCreate.Controls.Add(this.BtnCreate);
            this.pnCreate.Location = new System.Drawing.Point(0, 148);
            this.pnCreate.Margin = new System.Windows.Forms.Padding(0);
            this.pnCreate.Name = "pnCreate";
            this.pnCreate.Size = new System.Drawing.Size(327, 74);
            this.pnCreate.TabIndex = 7;
            // 
            // BtnCreate
            // 
            this.BtnCreate.BackColor = System.Drawing.Color.WhiteSmoke;
            this.BtnCreate.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BtnCreate.Font = new System.Drawing.Font("PT Sans", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnCreate.Image = ((System.Drawing.Image)(resources.GetObject("BtnCreate.Image")));
            this.BtnCreate.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnCreate.Location = new System.Drawing.Point(-1, -2);
            this.BtnCreate.Name = "BtnCreate";
            this.BtnCreate.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.BtnCreate.Size = new System.Drawing.Size(329, 78);
            this.BtnCreate.TabIndex = 2;
            this.BtnCreate.Text = "     Create";
            this.BtnCreate.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.BtnCreate.UseVisualStyleBackColor = false;
            this.BtnCreate.Click += new System.EventHandler(this.BtnCreate_Click);
            // 
            // menuTransition
            // 
            this.menuTransition.Enabled = true;
            this.menuTransition.Interval = 1;
            this.menuTransition.Tick += new System.EventHandler(this.menuTransition_Tick);
            // 
            // sidebarTransition
            // 
            this.sidebarTransition.Interval = 1;
            this.sidebarTransition.Tick += new System.EventHandler(this.sidebarTransition_Tick);
            // 
            // foreverClose1
            // 
            this.foreverClose1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.foreverClose1.BackColor = System.Drawing.Color.White;
            this.foreverClose1.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(47)))), ((int)(((byte)(49)))));
            this.foreverClose1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.foreverClose1.DefaultLocation = true;
            this.foreverClose1.DownColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.foreverClose1.Font = new System.Drawing.Font("Marlett", 10F);
            this.foreverClose1.Location = new System.Drawing.Point(1569, 12);
            this.foreverClose1.Name = "foreverClose1";
            this.foreverClose1.OverColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.foreverClose1.Size = new System.Drawing.Size(18, 18);
            this.foreverClose1.TabIndex = 3;
            this.foreverClose1.Text = "foreverClose1";
            this.foreverClose1.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(243)))), ((int)(((byte)(243)))));
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(1599, 999);
            this.Controls.Add(this.Sidebar);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.IsMdiContainer = true;
            this.Name = "Form1";
            this.Text = "Form1";
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseDown);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.BtnHam)).EndInit();
            this.Sidebar.ResumeLayout(false);
            this.pnHome.ResumeLayout(false);
            this.pnSearch.ResumeLayout(false);
            this.menuContainer.ResumeLayout(false);
            this.pnManage.ResumeLayout(false);
            this.pnDelete.ResumeLayout(false);
            this.pnCreate.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label Title;
        private System.Windows.Forms.FlowLayoutPanel Sidebar;
        private System.Windows.Forms.Button BtnHome;
        private System.Windows.Forms.Button BtnSearch;
        private System.Windows.Forms.Button BtnManage;
        private System.Windows.Forms.Button BtnCreate;
        private System.Windows.Forms.Panel pnCreate;
        private System.Windows.Forms.Panel pnDelete;
        private System.Windows.Forms.Button BtnDelete;
        private System.Windows.Forms.Timer menuTransition;
        public System.Windows.Forms.FlowLayoutPanel menuContainer;
        private System.Windows.Forms.Timer sidebarTransition;
        public System.Windows.Forms.PictureBox BtnHam;
        private System.Windows.Forms.Panel pnManage;
        private System.Windows.Forms.Panel pnHome;
        private System.Windows.Forms.Panel pnSearch;
        private ReaLTaiizor.Controls.ForeverClose foreverClose1;
    }
}

