namespace ZoneControl
{
    partial class Form2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            this.tblPanel = new System.Windows.Forms.TableLayoutPanel();
            this.fooldal = new System.Windows.Forms.Panel();
            this.aktRecNev = new System.Windows.Forms.Label();
            this.aktRecLabel = new System.Windows.Forms.Label();
            this.zonecontrolLabel = new System.Windows.Forms.Label();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.menuStatisztika = new System.Windows.Forms.Label();
            this.menuNaplo = new System.Windows.Forms.Label();
            this.menuJog = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.statKep = new System.Windows.Forms.PictureBox();
            this.tblPanel.SuspendLayout();
            this.fooldal.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.statKep)).BeginInit();
            this.SuspendLayout();
            // 
            // tblPanel
            // 
            this.tblPanel.ColumnCount = 1;
            this.tblPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tblPanel.Controls.Add(this.fooldal, 0, 0);
            this.tblPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblPanel.Location = new System.Drawing.Point(0, 0);
            this.tblPanel.Name = "tblPanel";
            this.tblPanel.RowCount = 1;
            this.tblPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tblPanel.Size = new System.Drawing.Size(1134, 613);
            this.tblPanel.TabIndex = 0;
            // 
            // fooldal
            // 
            this.fooldal.BackColor = System.Drawing.Color.WhiteSmoke;
            this.fooldal.Controls.Add(this.pictureBox1);
            this.fooldal.Controls.Add(this.statKep);
            this.fooldal.Controls.Add(this.menuJog);
            this.fooldal.Controls.Add(this.menuNaplo);
            this.fooldal.Controls.Add(this.menuStatisztika);
            this.fooldal.Controls.Add(this.flowLayoutPanel1);
            this.fooldal.Controls.Add(this.zonecontrolLabel);
            this.fooldal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fooldal.Font = new System.Drawing.Font("MS Reference Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.fooldal.Location = new System.Drawing.Point(3, 3);
            this.fooldal.Name = "fooldal";
            this.fooldal.Size = new System.Drawing.Size(1128, 607);
            this.fooldal.TabIndex = 0;
            // 
            // aktRecNev
            // 
            this.aktRecNev.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.aktRecNev.AutoSize = true;
            this.aktRecNev.Font = new System.Drawing.Font("MS Reference Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.aktRecNev.Location = new System.Drawing.Point(110, 0);
            this.aktRecNev.Name = "aktRecNev";
            this.aktRecNev.Size = new System.Drawing.Size(30, 20);
            this.aktRecNev.TabIndex = 2;
            this.aktRecNev.Text = "---";
            // 
            // aktRecLabel
            // 
            this.aktRecLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.aktRecLabel.AutoSize = true;
            this.aktRecLabel.Font = new System.Drawing.Font("MS Reference Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.aktRecLabel.Location = new System.Drawing.Point(3, 0);
            this.aktRecLabel.Name = "aktRecLabel";
            this.aktRecLabel.Size = new System.Drawing.Size(101, 20);
            this.aktRecLabel.TabIndex = 1;
            this.aktRecLabel.Text = "Recepció ||";
            // 
            // zonecontrolLabel
            // 
            this.zonecontrolLabel.Font = new System.Drawing.Font("MS Reference Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.zonecontrolLabel.Location = new System.Drawing.Point(11, 23);
            this.zonecontrolLabel.Name = "zonecontrolLabel";
            this.zonecontrolLabel.Size = new System.Drawing.Size(244, 44);
            this.zonecontrolLabel.TabIndex = 0;
            this.zonecontrolLabel.Text = "Z o n e C o n t r o l";
            this.zonecontrolLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanel1.Controls.Add(this.aktRecLabel);
            this.flowLayoutPanel1.Controls.Add(this.aktRecNev);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(875, 36);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(250, 44);
            this.flowLayoutPanel1.TabIndex = 3;
            // 
            // menuStatisztika
            // 
            this.menuStatisztika.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.menuStatisztika.Location = new System.Drawing.Point(11, 99);
            this.menuStatisztika.Name = "menuStatisztika";
            this.menuStatisztika.Size = new System.Drawing.Size(219, 27);
            this.menuStatisztika.TabIndex = 4;
            this.menuStatisztika.Text = "Statisztikák";
            // 
            // menuNaplo
            // 
            this.menuNaplo.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.menuNaplo.Location = new System.Drawing.Point(12, 176);
            this.menuNaplo.Name = "menuNaplo";
            this.menuNaplo.Size = new System.Drawing.Size(219, 27);
            this.menuNaplo.TabIndex = 5;
            this.menuNaplo.Text = "Belépési napló";
            // 
            // menuJog
            // 
            this.menuJog.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.menuJog.Location = new System.Drawing.Point(11, 138);
            this.menuJog.Name = "menuJog";
            this.menuJog.Size = new System.Drawing.Size(244, 27);
            this.menuJog.TabIndex = 6;
            this.menuJog.Text = "Vendégek és jogosultságok";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::ZoneControl.Properties.Resources.venJog2;
            this.pictureBox1.Location = new System.Drawing.Point(226, 135);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(29, 27);
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            // 
            // statKep
            // 
            this.statKep.Image = global::ZoneControl.Properties.Resources.statisztika2;
            this.statKep.Location = new System.Drawing.Point(108, 95);
            this.statKep.Name = "statKep";
            this.statKep.Size = new System.Drawing.Size(29, 27);
            this.statKep.TabIndex = 7;
            this.statKep.TabStop = false;
            // 
            // Form2
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1134, 613);
            this.Controls.Add(this.tblPanel);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form2";
            this.Text = "Recepció";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.tblPanel.ResumeLayout(false);
            this.fooldal.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.statKep)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tblPanel;
        private System.Windows.Forms.Panel fooldal;
        private System.Windows.Forms.Label zonecontrolLabel;
        private System.Windows.Forms.Label aktRecLabel;
        private System.Windows.Forms.Label aktRecNev;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Label menuStatisztika;
        private System.Windows.Forms.Label menuJog;
        private System.Windows.Forms.Label menuNaplo;
        private System.Windows.Forms.PictureBox statKep;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}