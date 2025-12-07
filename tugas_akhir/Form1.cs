using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace tugas_akhir
{
    public partial class Form1 : Form
    {
        private DataTable cartDataTable;
        private decimal totalAmount = 0;
        private decimal discountPercent = 0;
        private decimal finalAmount = 0;

        public Form1()
        {
            InitializeComponent();
            InitializeCart();
        }

        private void InitializeCart()
        {
            cartDataTable = new DataTable();
            cartDataTable.Columns.Add("ProductId", typeof(int));
            cartDataTable.Columns.Add("ProductName", typeof(string));
            cartDataTable.Columns.Add("Quantity", typeof(int));
            cartDataTable.Columns.Add("Price", typeof(decimal));
            cartDataTable.Columns.Add("Subtotal", typeof(decimal));
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DatabaseHelper.InitializeDatabase();

            string[] kategori = { "Semua", "Snack", "Makanan instan", "Minuman", "Body Care" };

            foreach (var item in kategori)      
            {
                Button btn = new Button();
                btn.Text = item;
                btn.Width = 130;
                btn.Height = 50;
                btn.Dock = DockStyle.Top;
                btn.Margin = new Padding(10);
                btn.BackColor = Color.LightSteelBlue;
                btn.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);

                btn.Click += (s, ev) => {
                    LoadProducts(item);
                };
                panelKategori.Controls.Add(btn);
            }

            // Load all products initially
            LoadProducts("Semua");
        }

        private void LoadProducts(string category)
        {
            flowLayoutPanel1.Controls.Clear();
            DataTable products = DatabaseHelper.GetProductsByCategory(category);

            foreach (DataRow row in products.Rows)
            {
                Panel productPanel = new Panel();
                productPanel.Size = new Size(140, 160);
                productPanel.BorderStyle = BorderStyle.FixedSingle;
                productPanel.Margin = new Padding(10);
                productPanel.BackColor = Color.White;
                productPanel.Cursor = Cursors.Hand;

                Label lblName = new Label();
                lblName.Text = row["ProductName"].ToString();
                lblName.Location = new Point(10, 10);
                lblName.Size = new Size(120, 40);
                lblName.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
                lblName.TextAlign = ContentAlignment.TopCenter;

                Label lblPrice = new Label();
                lblPrice.Text = string.Format("Rp {0:N0}", row["Price"]);
                lblPrice.Location = new Point(10, 60);
                lblPrice.Size = new Size(120, 20);
                lblPrice.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular);
                lblPrice.TextAlign = ContentAlignment.MiddleCenter;

                Label lblStock = new Label();
                lblStock.Text = "Stok: " + row["Stock"].ToString();
                lblStock.Location = new Point(10, 85);
                lblStock.Size = new Size(120, 20);
                lblStock.Font = new Font("Microsoft Sans Serif", 8F);
                lblStock.TextAlign = ContentAlignment.MiddleCenter;
                lblStock.ForeColor = Color.Gray;

                Button btnAdd = new Button();
                btnAdd.Text = "Tambah";
                btnAdd.Location = new Point(10, 115);
                btnAdd.Size = new Size(120, 35);
                btnAdd.BackColor = Color.SteelBlue;
                btnAdd.ForeColor = Color.White;
                btnAdd.FlatStyle = FlatStyle.Flat;

                int productId = Convert.ToInt32(row["ProductId"]);
                string productName = row["ProductName"].ToString();
                decimal price = Convert.ToDecimal(row["Price"]);

                btnAdd.Click += (s, ev) => {
                    AddToCart(productId, productName, price);
                };

                productPanel.Controls.Add(lblName);
                productPanel.Controls.Add(lblPrice);
                productPanel.Controls.Add(lblStock);
                productPanel.Controls.Add(btnAdd);

                flowLayoutPanel1.Controls.Add(productPanel);
            }
        }

        private void AddToCart(int productId, string productName, decimal price)
        {
            // Check if product already in cart
            DataRow existingRow = null;
            foreach (DataRow row in cartDataTable.Rows)
            {
                if (Convert.ToInt32(row["ProductId"]) == productId)
                {
                    existingRow = row;
                    break;
                }
            }

            if (existingRow != null)
            {
                // Update quantity
                int qty = Convert.ToInt32(existingRow["Quantity"]) + 1;
                existingRow["Quantity"] = qty;
                existingRow["Subtotal"] = qty * price;
            }
            else
            {
                // Add new row
                DataRow newRow = cartDataTable.NewRow();
                newRow["ProductId"] = productId;
                newRow["ProductName"] = productName;
                newRow["Quantity"] = 1;
                newRow["Price"] = price;
                newRow["Subtotal"] = price;
                cartDataTable.Rows.Add(newRow);
            }

            UpdateCartDisplay();
            CalculateTotal();
        }

        private void UpdateCartDisplay()
        {
            listView1.Items.Clear();

            foreach (DataRow row in cartDataTable.Rows)
            {
                ListViewItem item = new ListViewItem(row["ProductName"].ToString());
                item.SubItems.Add(row["Quantity"].ToString());
                item.SubItems.Add(string.Format("Rp {0:N0}", row["Price"]));
                item.SubItems.Add(string.Format("Rp {0:N0}", row["Subtotal"]));
                item.Tag = row;
                listView1.Items.Add(item);
            }
        }

        private void CalculateTotal()
        {
            totalAmount = 0;
            foreach (DataRow row in cartDataTable.Rows)
            {
                totalAmount += Convert.ToDecimal(row["Subtotal"]);
            }

            decimal discountAmount = totalAmount * (discountPercent / 100);
            finalAmount = totalAmount - discountAmount;

            // Update labels with strikethrough for original price if discount applied
            if (discountPercent > 0)
            {
                lblTotalAmount.Text = string.Format("Subtotal: Rp {0:N0}", totalAmount);
                lblTotalAmount.Font = new Font(lblTotalAmount.Font, FontStyle.Strikeout);
                lblFinalAmount.Text = string.Format("Total Bayar: Rp {0:N0} (Diskon {1}%)", finalAmount, discountPercent);
            }
            else
            {
                lblTotalAmount.Text = string.Format("Subtotal: Rp {0:N0}", totalAmount);
                lblTotalAmount.Font = new Font(lblTotalAmount.Font, FontStyle.Regular);
                lblFinalAmount.Text = string.Format("Total Bayar: Rp {0:N0}", finalAmount);
            }
        }

        private void btnApplyDiscount_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtDiscount.Text, out decimal discount))
            {
                if (discount >= 0 && discount <= 100)
                {
                    discountPercent = discount;
                    CalculateTotal();
                }
                else
                {
                    MessageBox.Show("Diskon harus antara 0-100%", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Masukkan angka yang valid untuk diskon", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Hapus semua item dari keranjang?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                cartDataTable.Clear();
                UpdateCartDisplay();
                discountPercent = 0;
                txtDiscount.Text = "0";
                CalculateTotal();
            }
        }

        private void btnQRIS_Click(object sender, EventArgs e)
        {
            if (cartDataTable.Rows.Count == 0)
            {
                MessageBox.Show("Keranjang masih kosong!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PaymentQRISForm qrisForm = new PaymentQRISForm(finalAmount);
            if (qrisForm.ShowDialog() == DialogResult.OK)
            {
                SaveTransaction("QRIS");
            }
        }

        private void btnCash_Click(object sender, EventArgs e)
        {
            if (cartDataTable.Rows.Count == 0)
            {
                MessageBox.Show("Keranjang masih kosong!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PaymentCashForm cashForm = new PaymentCashForm(finalAmount);
            if (cashForm.ShowDialog() == DialogResult.OK)
            {
                SaveTransaction("CASH");
            }
        }

        private void SaveTransaction(string paymentMethod)
        {
            try
            {
                DatabaseHelper.SaveTransaction(DateTime.Now, totalAmount, discountPercent, finalAmount, paymentMethod, cartDataTable);
                MessageBox.Show("Transaksi berhasil disimpan!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Reset form
                cartDataTable.Clear();
                UpdateCartDisplay();
                discountPercent = 0;
                txtDiscount.Text = "0";
                CalculateTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void listView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                if (listView1.SelectedItems.Count > 0)
                {
                    DataRow row = (DataRow)listView1.SelectedItems[0].Tag;
                    cartDataTable.Rows.Remove(row);
                    UpdateCartDisplay();
                    CalculateTotal();
                }
            }
        }
    }
}
