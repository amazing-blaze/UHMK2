using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SimulasiTokenListrik2
{
    public partial class Form1 : Form
    {
        public static List<string> daftarToken = new List<string>();
        public static int saldoListrik = 0;

        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            UpdateSaldo();
            UpdateDaftarToken();
        }

        private void UpdateSaldo()
        {
            lblSaldo.Text = "Rp " + saldoListrik.ToString("N0");
        }

        private void UpdateDaftarToken()
        {
            listBoxToken.Items.Clear();
            foreach (var token in daftarToken)
            {
                listBoxToken.Items.Add(token);
            }
        }

        private void btnHalaman2_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.ShowDialog();
            UpdateSaldo();
            UpdateDaftarToken();
        }
    }
}
