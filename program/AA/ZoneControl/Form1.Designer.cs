namespace ZoneControl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.rBeLabel = new System.Windows.Forms.Label();
            this.rEmailLabel = new System.Windows.Forms.Label();
            this.rjelszoLabel = new System.Windows.Forms.Label();
            this.rBelepes = new System.Windows.Forms.Button();
            this.rJelszoBe = new System.Windows.Forms.TextBox();
            this.rEmailBe = new System.Windows.Forms.TextBox();
            this.jelszoMegj = new System.Windows.Forms.Button();
            this.hibasEmail = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.tableLayoutPanel1.AutoSize = true;
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 47.35883F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 52.64117F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 261F));
            this.tableLayoutPanel1.Controls.Add(this.rBeLabel, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.rEmailLabel, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.rjelszoLabel, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.rBelepes, 1, 6);
            this.tableLayoutPanel1.Controls.Add(this.rJelszoBe, 1, 5);
            this.tableLayoutPanel1.Controls.Add(this.rEmailBe, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.jelszoMegj, 2, 5);
            this.tableLayoutPanel1.Controls.Add(this.hibasEmail, 2, 3);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(152, 72);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 8;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 42.85714F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 57.14286F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 67F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 51F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 106F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(814, 451);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // rBeLabel
            // 
            this.rBeLabel.AutoSize = true;
            this.rBeLabel.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.rBeLabel.ForeColor = System.Drawing.Color.Gray;
            this.rBeLabel.Location = new System.Drawing.Point(264, 39);
            this.rBeLabel.MaximumSize = new System.Drawing.Size(285, 50);
            this.rBeLabel.MinimumSize = new System.Drawing.Size(285, 50);
            this.rBeLabel.Name = "rBeLabel";
            this.rBeLabel.Size = new System.Drawing.Size(285, 50);
            this.rBeLabel.TabIndex = 0;
            this.rBeLabel.Text = "Jelentkezz be a saját munkatársi fiókoddal";
            // 
            // rEmailLabel
            // 
            this.rEmailLabel.AutoSize = true;
            this.rEmailLabel.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.rEmailLabel.ForeColor = System.Drawing.Color.Black;
            this.rEmailLabel.Location = new System.Drawing.Point(264, 92);
            this.rEmailLabel.MaximumSize = new System.Drawing.Size(130, 40);
            this.rEmailLabel.MinimumSize = new System.Drawing.Size(130, 40);
            this.rEmailLabel.Name = "rEmailLabel";
            this.rEmailLabel.Size = new System.Drawing.Size(130, 40);
            this.rEmailLabel.TabIndex = 1;
            this.rEmailLabel.Text = "E-mail cím";
            this.rEmailLabel.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // rjelszoLabel
            // 
            this.rjelszoLabel.AutoSize = true;
            this.rjelszoLabel.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.rjelszoLabel.ForeColor = System.Drawing.Color.Black;
            this.rjelszoLabel.Location = new System.Drawing.Point(264, 184);
            this.rjelszoLabel.MinimumSize = new System.Drawing.Size(285, 40);
            this.rjelszoLabel.Name = "rjelszoLabel";
            this.rjelszoLabel.Size = new System.Drawing.Size(285, 40);
            this.rjelszoLabel.TabIndex = 2;
            this.rjelszoLabel.Text = "Jelszó";
            this.rjelszoLabel.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // rBelepes
            // 
            this.rBelepes.BackColor = System.Drawing.Color.SeaGreen;
            this.rBelepes.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.rBelepes.ForeColor = System.Drawing.Color.White;
            this.rBelepes.Location = new System.Drawing.Point(264, 296);
            this.rBelepes.Name = "rBelepes";
            this.rBelepes.Size = new System.Drawing.Size(285, 45);
            this.rBelepes.TabIndex = 3;
            this.rBelepes.Text = "Belépés a recepcióra";
            this.rBelepes.UseVisualStyleBackColor = false;
            this.rBelepes.Click += new System.EventHandler(this.rBelepes_Click);
            // 
            // rJelszoBe
            // 
            this.rJelszoBe.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.rJelszoBe.Location = new System.Drawing.Point(264, 229);
            this.rJelszoBe.MaximumSize = new System.Drawing.Size(283, 40);
            this.rJelszoBe.MinimumSize = new System.Drawing.Size(283, 40);
            this.rJelszoBe.Name = "rJelszoBe";
            this.rJelszoBe.Size = new System.Drawing.Size(283, 40);
            this.rJelszoBe.TabIndex = 5;
            // 
            // rEmailBe
            // 
            this.rEmailBe.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.rEmailBe.Location = new System.Drawing.Point(264, 143);
            this.rEmailBe.MaximumSize = new System.Drawing.Size(283, 40);
            this.rEmailBe.MinimumSize = new System.Drawing.Size(283, 40);
            this.rEmailBe.Name = "rEmailBe";
            this.rEmailBe.Size = new System.Drawing.Size(283, 40);
            this.rEmailBe.TabIndex = 4;
            this.rEmailBe.TextChanged += new System.EventHandler(this.rEmailBe_TextChanged);
            // 
            // jelszoMegj
            // 
            this.jelszoMegj.Image = global::ZoneControl.Properties.Resources.jelszoNo;
            this.jelszoMegj.Location = new System.Drawing.Point(555, 229);
            this.jelszoMegj.Name = "jelszoMegj";
            this.jelszoMegj.Size = new System.Drawing.Size(42, 40);
            this.jelszoMegj.TabIndex = 6;
            this.jelszoMegj.UseVisualStyleBackColor = true;
            this.jelszoMegj.Click += new System.EventHandler(this.jelszoMegj_Click);
            // 
            // hibasEmail
            // 
            this.hibasEmail.AutoSize = true;
            this.hibasEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.hibasEmail.ForeColor = System.Drawing.Color.Red;
            this.hibasEmail.Location = new System.Drawing.Point(555, 140);
            this.hibasEmail.MaximumSize = new System.Drawing.Size(170, 40);
            this.hibasEmail.MinimumSize = new System.Drawing.Size(170, 40);
            this.hibasEmail.Name = "hibasEmail";
            this.hibasEmail.Size = new System.Drawing.Size(170, 40);
            this.hibasEmail.TabIndex = 7;
            this.hibasEmail.Text = "Nem megfelelő formátum";
            this.hibasEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1107, 597);
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Bejelentkezés";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label rBeLabel;
        private System.Windows.Forms.Label rEmailLabel;
        private System.Windows.Forms.Label rjelszoLabel;
        private System.Windows.Forms.Button rBelepes;
        private System.Windows.Forms.TextBox rEmailBe;
        private System.Windows.Forms.TextBox rJelszoBe;
        private System.Windows.Forms.Button jelszoMegj;
        private System.Windows.Forms.Label hibasEmail;
    }
}

