using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.IO;

namespace ZoneControl
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }
        
        public string emailpelda = "nev@szalloda.hu";


        private void Form1_Load(object sender, EventArgs e)
        {
            rEmailLabel.ForeColor = Color.FromArgb(31,120,89);
            rjelszoLabel.ForeColor = Color.FromArgb(31,120,89);
            rBelepes.BackColor = Color.FromArgb(31, 120, 89);
            rBelepes.ForeColor = Color.White;
            jelszoMegj.Text = string.Empty;
            jelszoMegj.Image = Image.FromFile("jelszoNo.png");

            if (rEmailBe.Text == "")
            {
                rEmailBe.Text = emailpelda;
                rEmailBe.ForeColor = Color.Gray;
            }




            var serverKapcsolat = new MySqlConnectionStringBuilder { Server = "127.0.0.1", Database = "zonecontrol", UserID = "root", Password = "mysql" };
            MySqlConnection kapcsolat;
            kapcsolat = new MySqlConnection(serverKapcsolat.ConnectionString);
            kapcsolat.Open();


        }

        private void jelszoMegj_Click(object sender, EventArgs e)
        {

            if (jelszoMegj.Tag == null || jelszoMegj.Tag.ToString() == "no")
            {
                jelszoMegj.Image = Image.FromFile("jelszoYes.png");
                jelszoMegj.Tag = "yes";
            }
            else
            {
                jelszoMegj.Image = Image.FromFile("jelszoNo.png");
                jelszoMegj.Tag = "no";
            }

        }

        private void rEmailBe_TextChanged(object sender, EventArgs e)
        {
            if (rEmailBe.Text == "")
            {
                rEmailBe.Text = emailpelda;
                rEmailBe.ForeColor = Color.Gray;
            }
            else
            {
                rEmailBe.ForeColor = Color.Black;
            }
        }
    }
}
