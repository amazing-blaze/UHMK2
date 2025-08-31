using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimulasiTokenListrik2
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void btn25_Click(object sender, EventArgs e)
        {
            TambahToken(25000);
        }

        private void btn50_Click(object sender, EventArgs e)
        {
            TambahToken(50000);
        }

        private void btn100_Click(object sender, EventArgs e)
        {
            TambahToken(100000);
        }

        private void TambahToken(int nominal)
        {
            string token = GenerateToken();
            Form1.daftarToken.Add(token);
            Form1.saldoListrik += nominal;
            MessageBox.Show($"Token {token} berhasil ditambahkan!\nNominal: Rp {nominal:N0}");
        }

        private string GenerateToken()
        {
            Random rand = new Random();
            string token = "";
            for (int i = 0; i < 12; i++)
            {
                token += rand.Next(0, 10).ToString();
            }
            return token;
        }
    }
}
