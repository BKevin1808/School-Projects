namespace Ball_Kollision_Test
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
            this.SpielTimer = new System.Windows.Forms.Timer(this.components);
            this.Strich_Links = new System.Windows.Forms.PictureBox();
            this.Strich_Rechts = new System.Windows.Forms.PictureBox();
            this.Label_Score = new System.Windows.Forms.Label();
            this.Label_Actual_Score = new System.Windows.Forms.Label();
            this.Label_Ball_Pos_Y = new System.Windows.Forms.Label();
            this.Label_Ball_Pos_X = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.Strich_Links)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Strich_Rechts)).BeginInit();
            this.SuspendLayout();
            // 
            // SpielTimer
            // 
            this.SpielTimer.Enabled = true;
            this.SpielTimer.Interval = 1;
            this.SpielTimer.Tick += new System.EventHandler(this.TickHappening);
            // 
            // Strich_Links
            // 
            this.Strich_Links.BackColor = System.Drawing.Color.LawnGreen;
            this.Strich_Links.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Strich_Links.Location = new System.Drawing.Point(12, 422);
            this.Strich_Links.Name = "Strich_Links";
            this.Strich_Links.Size = new System.Drawing.Size(17, 155);
            this.Strich_Links.TabIndex = 0;
            this.Strich_Links.TabStop = false;
            // 
            // Strich_Rechts
            // 
            this.Strich_Rechts.BackColor = System.Drawing.Color.LawnGreen;
            this.Strich_Rechts.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.Strich_Rechts.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Strich_Rechts.Location = new System.Drawing.Point(1449, 422);
            this.Strich_Rechts.Name = "Strich_Rechts";
            this.Strich_Rechts.Size = new System.Drawing.Size(17, 155);
            this.Strich_Rechts.TabIndex = 1;
            this.Strich_Rechts.TabStop = false;
            // 
            // Label_Score
            // 
            this.Label_Score.AutoSize = true;
            this.Label_Score.Font = new System.Drawing.Font("Ofform", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label_Score.ForeColor = System.Drawing.Color.LawnGreen;
            this.Label_Score.Location = new System.Drawing.Point(650, 9);
            this.Label_Score.Name = "Label_Score";
            this.Label_Score.Size = new System.Drawing.Size(134, 29);
            this.Label_Score.TabIndex = 2;
            this.Label_Score.Text = "Score -";
            // 
            // Label_Actual_Score
            // 
            this.Label_Actual_Score.AutoSize = true;
            this.Label_Actual_Score.Font = new System.Drawing.Font("Ofform", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label_Actual_Score.ForeColor = System.Drawing.Color.LawnGreen;
            this.Label_Actual_Score.Location = new System.Drawing.Point(780, 9);
            this.Label_Actual_Score.Name = "Label_Actual_Score";
            this.Label_Actual_Score.Size = new System.Drawing.Size(35, 29);
            this.Label_Actual_Score.TabIndex = 3;
            this.Label_Actual_Score.Text = "0";
            // 
            // Label_Ball_Pos_Y
            // 
            this.Label_Ball_Pos_Y.AutoSize = true;
            this.Label_Ball_Pos_Y.BackColor = System.Drawing.Color.Transparent;
            this.Label_Ball_Pos_Y.ForeColor = System.Drawing.Color.White;
            this.Label_Ball_Pos_Y.Location = new System.Drawing.Point(682, 602);
            this.Label_Ball_Pos_Y.Name = "Label_Ball_Pos_Y";
            this.Label_Ball_Pos_Y.Size = new System.Drawing.Size(85, 20);
            this.Label_Ball_Pos_Y.TabIndex = 4;
            this.Label_Ball_Pos_Y.Text = "Ball Pos Y:";
            // 
            // Label_Ball_Pos_X
            // 
            this.Label_Ball_Pos_X.AutoSize = true;
            this.Label_Ball_Pos_X.BackColor = System.Drawing.Color.Transparent;
            this.Label_Ball_Pos_X.ForeColor = System.Drawing.Color.White;
            this.Label_Ball_Pos_X.Location = new System.Drawing.Point(682, 557);
            this.Label_Ball_Pos_X.Name = "Label_Ball_Pos_X";
            this.Label_Ball_Pos_X.Size = new System.Drawing.Size(85, 20);
            this.Label_Ball_Pos_X.TabIndex = 5;
            this.Label_Ball_Pos_X.Text = "Ball Pos X:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.Brown;
            this.label1.Location = new System.Drawing.Point(773, 557);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(18, 20);
            this.label1.TabIndex = 6;
            this.label1.Text = "0";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label2.Location = new System.Drawing.Point(773, 602);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(18, 20);
            this.label2.TabIndex = 7;
            this.label2.Text = "0";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DimGray;
            this.ClientSize = new System.Drawing.Size(1478, 944);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Label_Ball_Pos_X);
            this.Controls.Add(this.Label_Ball_Pos_Y);
            this.Controls.Add(this.Label_Actual_Score);
            this.Controls.Add(this.Label_Score);
            this.Controls.Add(this.Strich_Rechts);
            this.Controls.Add(this.Strich_Links);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Name = "Form1";
            this.Text = "Form1";
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.PaintCircle);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.key_ist_down);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.key_ist_up);
            ((System.ComponentModel.ISupportInitialize)(this.Strich_Links)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Strich_Rechts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer SpielTimer;
        private System.Windows.Forms.PictureBox Strich_Links;
        private System.Windows.Forms.PictureBox Strich_Rechts;
        private System.Windows.Forms.Label Label_Score;
        private System.Windows.Forms.Label Label_Actual_Score;
        private System.Windows.Forms.Label Label_Ball_Pos_Y;
        private System.Windows.Forms.Label Label_Ball_Pos_X;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}

