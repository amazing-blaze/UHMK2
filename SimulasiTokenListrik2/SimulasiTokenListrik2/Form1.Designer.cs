using SimulasiTokenListrik2;
using System;
using System.Windows.Forms;

namespace SimulasiTokenListrik2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblSaldo;
        private System.Windows.Forms.ListBox listBoxToken;
        private System.Windows.Forms.Button btnHalaman2;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.lblSaldo = new System.Windows.Forms.Label();
            this.listBoxToken = new System.Windows.Forms.ListBox();
            this.btnHalaman2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(107, 19);
            this.label1.TabIndex = 0;
            this.label1.Text = "Saldo Listrik : ";
            // 
            // lblSaldo
            // 
            this.lblSaldo.AutoSize = true;
            this.lblSaldo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSaldo.Location = new System.Drawing.Point(130, 20);
            this.lblSaldo.Name = "lblSaldo";
            this.lblSaldo.Size = new System.Drawing.Size(17, 19);
            this.lblSaldo.TabIndex = 1;
            this.lblSaldo.Text = "0";
            // 
            // listBoxToken
            // 
            this.listBoxToken.FormattingEnabled = true;
            this.listBoxToken.ItemHeight = 15;
            this.listBoxToken.Location = new System.Drawing.Point(20, 60);
            this.listBoxToken.Name = "listBoxToken";
            this.listBoxToken.Size = new System.Drawing.Size(250, 154);
            this.listBoxToken.TabIndex = 2;
            // 
            // btnHalaman2
            // 
            this.btnHalaman2.Location = new System.Drawing.Point(20, 230);
            this.btnHalaman2.Name = "btnHalaman2";
            this.btnHalaman2.Size = new System.Drawing.Size(150, 30);
            this.btnHalaman2.TabIndex = 3;
            this.btnHalaman2.Text = "Isi Token Listrik";
            this.btnHalaman2.UseVisualStyleBackColor = true;
            this.btnHalaman2.Click += new System.EventHandler(this.btnHalaman2_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(320, 280);
            this.Controls.Add(this.btnHalaman2);
            this.Controls.Add(this.listBoxToken);
            this.Controls.Add(this.lblSaldo);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Cek Token Listrik";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

