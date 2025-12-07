using System;
using System.Drawing;
using System.Windows.Forms;

namespace tugas_akhir
{
    public partial class PaymentQRISForm : Form
    {
        private decimal amount;

        public PaymentQRISForm(decimal amount)
        {
            InitializeComponent();
            this.amount = amount;
        }

        private void PaymentQRISForm_Load(object sender, EventArgs e)
        {
            lblAmount.Text = string.Format("Total Pembayaran: Rp {0:N0}", amount);
            
            // Generate simple QRIS-like image (you can replace with actual QR code generator)
            GenerateQRISImage();
        }

        private void GenerateQRISImage()
        {
            // For demonstration, create a simple placeholder
            // In real application, use QR Code library like ZXing.Net or QRCoder
            Bitmap bmp = new Bitmap(250, 250);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.DrawRectangle(Pens.Black, 10, 10, 230, 230);
                
                // Draw QRIS text
                Font font = new Font("Arial", 16, FontStyle.Bold);
                string qrisText = "QRIS CODE\n\nScan untuk membayar\n\nRp " + string.Format("{0:N0}", amount);
                SizeF textSize = g.MeasureString(qrisText, font);
                g.DrawString(qrisText, font, Brushes.Black, new PointF((250 - textSize.Width) / 2, 80));
            }
            
            pictureBoxQRIS.Image = bmp;
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Apakah pembayaran sudah diterima?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void InitializeComponent()
        {
            this.lblAmount = new System.Windows.Forms.Label();
            this.pictureBoxQRIS = new System.Windows.Forms.PictureBox();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxQRIS)).BeginInit();
            this.SuspendLayout();
            // 
            // lblAmount
            // 
            this.lblAmount.AutoSize = true;
            this.lblAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblAmount.Location = new System.Drawing.Point(30, 50);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(200, 20);
            this.lblAmount.TabIndex = 0;
            this.lblAmount.Text = "Total Pembayaran: Rp 0";
            // 
            // pictureBoxQRIS
            // 
            this.pictureBoxQRIS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxQRIS.Location = new System.Drawing.Point(75, 90);
            this.pictureBoxQRIS.Name = "pictureBoxQRIS";
            this.pictureBoxQRIS.Size = new System.Drawing.Size(250, 250);
            this.pictureBoxQRIS.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxQRIS.TabIndex = 1;
            this.pictureBoxQRIS.TabStop = false;
            // 
            // btnConfirm
            // 
            this.btnConfirm.BackColor = System.Drawing.Color.LimeGreen;
            this.btnConfirm.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnConfirm.ForeColor = System.Drawing.Color.White;
            this.btnConfirm.Location = new System.Drawing.Point(75, 360);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(120, 40);
            this.btnConfirm.TabIndex = 2;
            this.btnConfirm.Text = "Konfirmasi";
            this.btnConfirm.UseVisualStyleBackColor = false;
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Tomato;
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(205, 360);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(120, 40);
            this.btnCancel.TabIndex = 3;
            this.btnCancel.Text = "Batal";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(90, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(220, 26);
            this.lblTitle.TabIndex = 4;
            this.lblTitle.Text = "Pembayaran QRIS";
            // 
            // PaymentQRISForm
            // 
            this.ClientSize = new System.Drawing.Size(400, 420);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnConfirm);
            this.Controls.Add(this.pictureBoxQRIS);
            this.Controls.Add(this.lblAmount);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PaymentQRISForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "QRIS Payment";
            this.Load += new System.EventHandler(this.PaymentQRISForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxQRIS)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblAmount;
        private PictureBox pictureBoxQRIS;
        private Button btnConfirm;
        private Button btnCancel;
        private Label lblTitle;
    }
}