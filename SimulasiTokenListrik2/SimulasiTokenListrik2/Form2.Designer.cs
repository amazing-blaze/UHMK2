namespace SimulasiTokenListrik2
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btn25;
        private System.Windows.Forms.Button btn50;
        private System.Windows.Forms.Button btn100;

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
            this.btn25 = new System.Windows.Forms.Button();
            this.btn50 = new System.Windows.Forms.Button();
            this.btn100 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btn25
            // 
            this.btn25.Location = new System.Drawing.Point(20, 20);
            this.btn25.Name = "btn25";
            this.btn25.Size = new System.Drawing.Size(150, 30);
            this.btn25.TabIndex = 0;
            this.btn25.Text = "Isi Rp25.000";
            this.btn25.UseVisualStyleBackColor = true;
            this.btn25.Click += new System.EventHandler(this.btn25_Click);
            // 
            // btn50
            // 
            this.btn50.Location = new System.Drawing.Point(20, 70);
            this.btn50.Name = "btn50";
            this.btn50.Size = new System.Drawing.Size(150, 30);
            this.btn50.TabIndex = 1;
            this.btn50.Text = "Isi Rp50.000";
            this.btn50.UseVisualStyleBackColor = true;
            this.btn50.Click += new System.EventHandler(this.btn50_Click);
            // 
            // btn100
            // 
            this.btn100.Location = new System.Drawing.Point(20, 120);
            this.btn100.Name = "btn100";
            this.btn100.Size = new System.Drawing.Size(150, 30);
            this.btn100.TabIndex = 2;
            this.btn100.Text = "Isi Rp100.000";
            this.btn100.UseVisualStyleBackColor = true;
            this.btn100.Click += new System.EventHandler(this.btn100_Click);
            // 
            // Form2
            // 
            this.ClientSize = new System.Drawing.Size(200, 180);
            this.Controls.Add(this.btn100);
            this.Controls.Add(this.btn50);
            this.Controls.Add(this.btn25);
            this.Name = "Form2";
            this.Text = "Isi Token Listrik";
            this.ResumeLayout(false);
        }
    }
}