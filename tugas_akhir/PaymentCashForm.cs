using System;
using System.Drawing;
using System.Windows.Forms;

namespace tugas_akhir
{
    public partial class PaymentCashForm : Form
    {
        private decimal amount;

        public PaymentCashForm(decimal amount)
        {
            InitializeComponent();
            this.amount = amount;
        }

        private void PaymentCashForm_Load(object sender, EventArgs e)
        {
            lblAmount.Text = string.Format("Total Pembayaran: Rp {0:N0}", amount);
            txtCash.Focus();
        }

        private void txtCash_TextChanged(object sender, EventArgs e)
        {
            CalculateChange();
        }

        private void CalculateChange()
        {
            if (decimal.TryParse(txtCash.Text, out decimal cashAmount))
            {
                decimal change = cashAmount - amount;
                
                if (change >= 0)
                {
                    lblChange.Text = string.Format("Kembalian: Rp {0:N0}", change);
                    lblChange.ForeColor = Color.Green;
                    btnConfirm.Enabled = true;
                }
                else
                {
                    lblChange.Text = string.Format("Kurang: Rp {0:N0}", Math.Abs(change));
                    lblChange.ForeColor = Color.Red;
                    btnConfirm.Enabled = false;
                }
            }
            else
            {
                lblChange.Text = "Kembalian: Rp 0";
                lblChange.ForeColor = Color.Black;
                btnConfirm.Enabled = false;
            }
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void InitializeComponent()
        {
            this.lblAmount = new System.Windows.Forms.Label();
            this.lblCash = new System.Windows.Forms.Label();
            this.txtCash = new System.Windows.Forms.TextBox();
            this.lblChange = new System.Windows.Forms.Label();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblAmount
            // 
            this.lblAmount.AutoSize = true;
            this.lblAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblAmount.Location = new System.Drawing.Point(30, 60);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(200, 20);
            this.lblAmount.TabIndex = 0;
            this.lblAmount.Text = "Total Pembayaran: Rp 0";
            // 
            // lblCash
            // 
            this.lblCash.AutoSize = true;
            this.lblCash.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.lblCash.Location = new System.Drawing.Point(30, 100);
            this.lblCash.Name = "lblCash";
            this.lblCash.Size = new System.Drawing.Size(109, 18);
            this.lblCash.TabIndex = 1;
            this.lblCash.Text = "Uang Diterima:";
            // 
            // txtCash
            // 
            this.txtCash.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.txtCash.Location = new System.Drawing.Point(30, 125);
            this.txtCash.Name = "txtCash";
            this.txtCash.Size = new System.Drawing.Size(340, 26);
            this.txtCash.TabIndex = 2;
            this.txtCash.TextChanged += new System.EventHandler(this.txtCash_TextChanged);
            // 
            // lblChange
            // 
            this.lblChange.AutoSize = true;
            this.lblChange.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblChange.Location = new System.Drawing.Point(30, 170);
            this.lblChange.Name = "lblChange";
            this.lblChange.Size = new System.Drawing.Size(153, 24);
            this.lblChange.TabIndex = 3;
            this.lblChange.Text = "Kembalian: Rp 0";
            // 
            // btnConfirm
            // 
            this.btnConfirm.BackColor = System.Drawing.Color.LimeGreen;
            this.btnConfirm.Enabled = false;
            this.btnConfirm.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnConfirm.ForeColor = System.Drawing.Color.White;
            this.btnConfirm.Location = new System.Drawing.Point(30, 220);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(160, 40);
            this.btnConfirm.TabIndex = 4;
            this.btnConfirm.Text = "Konfirmasi";
            this.btnConfirm.UseVisualStyleBackColor = false;
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Tomato;
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(210, 220);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(160, 40);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "Batal";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(80, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(240, 26);
            this.lblTitle.TabIndex = 6;
            this.lblTitle.Text = "Pembayaran Tunai";
            // 
            // PaymentCashForm
            // 
            this.ClientSize = new System.Drawing.Size(400, 280);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnConfirm);
            this.Controls.Add(this.lblChange);
            this.Controls.Add(this.txtCash);
            this.Controls.Add(this.lblCash);
            this.Controls.Add(this.lblAmount);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PaymentCashForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Cash Payment";
            this.Load += new System.EventHandler(this.PaymentCashForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblAmount;
        private Label lblCash;
        private TextBox txtCash;
        private Label lblChange;
        private Button btnConfirm;
        private Button btnCancel;
        private Label lblTitle;
    }
}