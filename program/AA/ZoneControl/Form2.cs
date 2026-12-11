using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ZoneControl
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }

        string aktualisRecepcios = Form1.aktualisRecepcios;

        private void Form2_Load(object sender, EventArgs e)
        {
            zonecontrolLabel.ForeColor = Color.FromArgb(22, 85, 63);
            aktRecLabel.ForeColor = Color.FromArgb(22, 85, 63);
            aktRecNev.Text = aktualisRecepcios;
            aktRecNev.ForeColor = Color.Gray;
            

        }

        
    }
}
