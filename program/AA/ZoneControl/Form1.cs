using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.X509;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ZoneControl
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }

        public static string aktualisRecepcios = "";
        public static string rHelyesEmail = "";
        public static string rHelyesJelszo = "";
       


        private void Form1_Load(object sender, EventArgs e)
        {
            rEmailLabel.ForeColor = Color.FromArgb(22, 85, 63);
            rjelszoLabel.ForeColor = Color.FromArgb(22, 85, 63);
            rBelepes.BackColor = Color.FromArgb(22, 85, 63);
            rBelepes.ForeColor = Color.White;
            jelszoMegj.Text = string.Empty;
            jelszoMegj.Image = Image.FromFile("jelszoNo.png");
            rJelszoBe.UseSystemPasswordChar = !rJelszoBe.UseSystemPasswordChar;
            hibasEmail.Visible = false;

            var serverKapcsolat = new MySqlConnectionStringBuilder { Server = "127.0.0.1", Database = "zonecontrol", UserID = "root", Password = "mysql" };
            MySqlConnection kapcsolat;
            kapcsolat = new MySqlConnection(serverKapcsolat.ConnectionString);
            kapcsolat.Open();

            var lekerdezes = kapcsolat.CreateCommand();
            
            lekerdezes.CommandText = $"SELECT recepcios.nev, recepcios.email, recepcios.jelszo FROM recepcios";

            var olvaso = lekerdezes.ExecuteReader();
            while (olvaso.Read())
            {
                aktualisRecepcios = olvaso.GetString(0);
                rHelyesEmail = olvaso.GetString(1);
                rHelyesJelszo = olvaso.GetString(2);
            }
            olvaso.Close();



        }

        private void jelszoMegj_Click(object sender, EventArgs e)
        {

            if (jelszoMegj.Tag == null || jelszoMegj.Tag.ToString() == "no")
            {
                rJelszoBe.UseSystemPasswordChar = false;
                jelszoMegj.Image = Image.FromFile("jelszoYes.png");
                jelszoMegj.Tag = "yes";
                

            }
            else if (jelszoMegj.Tag.ToString() == "yes")
            {
                rJelszoBe.UseSystemPasswordChar = true;
                jelszoMegj.Image = Image.FromFile("jelszoNo.png");
                jelszoMegj.Tag = "no";
            }

        }

        private void rEmailBe_TextChanged(object sender, EventArgs e)
        {
            if (!rEmailBe.Text.Contains('@') || !rEmailBe.Text.Contains('.'))
            {
                hibasEmail.Visible = true;
            }
            else
            {
                hibasEmail.Visible = false;
            }

        }

        private void rBelepes_Click(object sender, EventArgs e)
        {
            if (rEmailBe.Text == rHelyesEmail && rJelszoBe.Text == rHelyesJelszo)
            {
                Form2 statisztika = new Form2();                
                statisztika.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Hibás e-mail cím vagy jelszó!");
            }
        }
    }
}
