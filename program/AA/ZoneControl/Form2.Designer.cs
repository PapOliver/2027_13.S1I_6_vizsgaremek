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
            this.fejlec = new System.Windows.Forms.Panel();
            this.zonecontrolLabel = new System.Windows.Forms.Label();
            this.aktRecLabel = new System.Windows.Forms.Label();
            this.aktRecNev = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.oldalValasztas = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.fejlec.SuspendLayout();
            this.panel1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // fejlec
            // 
            this.fejlec.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.fejlec.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.fejlec.Controls.Add(this.aktRecNev);
            this.fejlec.Controls.Add(this.aktRecLabel);
            this.fejlec.Controls.Add(this.zonecontrolLabel);
            this.fejlec.Location = new System.Drawing.Point(-3, 3);
            this.fejlec.Name = "fejlec";
            this.fejlec.Size = new System.Drawing.Size(1125, 85);
            this.fejlec.TabIndex = 2;
            // 
            // zonecontrolLabel
            // 
            this.zonecontrolLabel.AutoSize = true;
            this.zonecontrolLabel.Font = new System.Drawing.Font("Times New Roman", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.zonecontrolLabel.Location = new System.Drawing.Point(11, 20);
            this.zonecontrolLabel.MaximumSize = new System.Drawing.Size(230, 40);
            this.zonecontrolLabel.MinimumSize = new System.Drawing.Size(230, 40);
            this.zonecontrolLabel.Name = "zonecontrolLabel";
            this.zonecontrolLabel.Size = new System.Drawing.Size(230, 40);
            this.zonecontrolLabel.TabIndex = 0;
            this.zonecontrolLabel.Text = "Z o n e C o n t r o l";
            this.zonecontrolLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // aktRecLabel
            // 
            this.aktRecLabel.AutoSize = true;
            this.aktRecLabel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.aktRecLabel.Location = new System.Drawing.Point(820, 20);
            this.aktRecLabel.MaximumSize = new System.Drawing.Size(130, 40);
            this.aktRecLabel.MinimumSize = new System.Drawing.Size(130, 40);
            this.aktRecLabel.Name = "aktRecLabel";
            this.aktRecLabel.Size = new System.Drawing.Size(130, 40);
            this.aktRecLabel.TabIndex = 1;
            this.aktRecLabel.Text = "Aktuális recepciós:";
            this.aktRecLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // aktRecNev
            // 
            this.aktRecNev.AutoSize = true;
            this.aktRecNev.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.aktRecNev.Location = new System.Drawing.Point(956, 20);
            this.aktRecNev.MaximumSize = new System.Drawing.Size(155, 40);
            this.aktRecNev.MinimumSize = new System.Drawing.Size(155, 40);
            this.aktRecNev.Name = "aktRecNev";
            this.aktRecNev.Size = new System.Drawing.Size(155, 40);
            this.aktRecNev.TabIndex = 2;
            this.aktRecNev.Text = "----";
            this.aktRecNev.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            this.panel1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel1.Controls.Add(this.fejlec);
            this.panel1.Controls.Add(this.oldalValasztas);
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1126, 614);
            this.panel1.TabIndex = 0;
            // 
            // oldalValasztas
            // 
            this.oldalValasztas.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.oldalValasztas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.oldalValasztas.Location = new System.Drawing.Point(0, 86);
            this.oldalValasztas.Name = "oldalValasztas";
            this.oldalValasztas.Size = new System.Drawing.Size(222, 528);
            this.oldalValasztas.TabIndex = 1;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 99.29825F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 0.7017544F));
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(-3, -4);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1140, 620);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1134, 613);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "Form2";
            this.Text = "Statisztikák";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.fejlec.ResumeLayout(false);
            this.fejlec.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel fejlec;
        private System.Windows.Forms.Label aktRecNev;
        private System.Windows.Forms.Label aktRecLabel;
        private System.Windows.Forms.Label zonecontrolLabel;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel oldalValasztas;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    }
}