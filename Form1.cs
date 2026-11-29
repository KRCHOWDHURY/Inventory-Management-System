
using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace InventoryManagement
{
    public partial class Form1 : Form
    {
        private Inventory inventory = new Inventory();

        private BindingSource inventoryBindingSource =
            new BindingSource();

        public Form1()
        {
            InitializeComponent();

            // Connect form and control events
            this.Load += Form1_Load;

            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;

            dgvProducts.CellClick += dgvProducts_CellClick;
            txtSearch.TextChanged += txtSearch_TextChanged;
        }

        // LOAD PRODUCTS FROM DATABASE
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                inventory.Load();

                inventoryBindingSource.DataSource = inventory.Items;
                dgvProducts.DataSource = inventoryBindingSource;

                dgvProducts.Columns["StockValue"].HeaderText =
                    "Stock value";

                dgvProducts.Columns["FinalPrice"].HeaderText =
                    "Final price";

                dgvProducts.Columns["Note"].FillWeight = 220;
                dgvProducts.Columns["Name"].FillWeight = 140;

                dgvProducts.Columns["Price"]
                    .DefaultCellStyle.Format = "N2";

                dgvProducts.Columns["FinalPrice"]
                    .DefaultCellStyle.Format = "N2";

                dgvProducts.Columns["StockValue"]
                    .DefaultCellStyle.Format = "N2";

                UpdateTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database error: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // CREATE PRODUCT OBJECT
        private Product ReadProduct()
        {
            if (rdoPerishable.Checked)
            {
                return new PerishableProduct(
                    txtId.Text,
                    txtName.Text,
                    nudPrice.Value,
                    (int)nudQty.Value,
                    dtpExpiry.Value
                );
            }

            return new GeneralProduct(
                txtId.Text,
                txtName.Text,
                nudPrice.Value,
                (int)nudQty.Value
            );
        }

        // ADD PRODUCT
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                Product p = ReadProduct();

                inventory.Add(p);

                ApplySearch();
                UpdateTotal();
                ClearForm();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Check your input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Cannot add",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database error: " + ex.Message);
            }
        }

        // UPDATE PRODUCT
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                Product p = ReadProduct();

                inventory.Update(p);

                ApplySearch();
                UpdateTotal();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Cannot update",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // DELETE PRODUCT
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtId.Text.Trim() == "")
                return;

            DialogResult result = MessageBox.Show(
                "Delete product " + txtId.Text + "?",
                "Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                inventory.Remove(txtId.Text);

                ApplySearch();
                UpdateTotal();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Cannot delete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // SELECT PRODUCT FROM DATAGRIDVIEW
        private void dgvProducts_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            Product p =
                (Product)dgvProducts.Rows[e.RowIndex].DataBoundItem;

            txtId.Text = p.Id;
            txtId.ReadOnly = true;

            txtName.Text = p.Name;
            nudPrice.Value = p.Price;
            nudQty.Value = p.Quantity;

            PerishableProduct perishable =
                p as PerishableProduct;

            if (perishable != null)
            {
                rdoPerishable.Checked = true;
                dtpExpiry.Value = perishable.ExpiryDate;
            }
            else
            {
                rdoGeneral.Checked = true;
            }
        }

        // SEARCH PRODUCTS
        private void txtSearch_TextChanged(
            object sender,
            EventArgs e)
        {
            ApplySearch();
        }

        private void ApplySearch()
        {
            string key = txtSearch.Text.Trim().ToLower();

            if (key == "")
            {
                inventoryBindingSource.DataSource =
                    inventory.Items;
            }
            else
            {
                inventoryBindingSource.DataSource =
                    new BindingList<Product>(
                        inventory.Items
                        .Where(p =>
                            p.Name.ToLower().Contains(key) ||
                            p.Id.ToLower().Contains(key))
                        .ToList()
                    );
            }

            dgvProducts.DataSource = inventoryBindingSource;
        }

        // UPDATE TOTAL STOCK VALUE
        private void UpdateTotal()
        {
            lblTotalValue.Text =
                "Total Stock Value: Tk " +
                inventory.TotalValue.ToString("N2");
        }

        // CLEAR INPUT FIELDS
        private void ClearForm()
        {
            txtId.Clear();
            txtName.Clear();

            nudPrice.Value = nudPrice.Minimum;
            nudQty.Value = nudQty.Minimum;

            rdoGeneral.Checked = true;

            dtpExpiry.Value = DateTime.Today;

            txtId.ReadOnly = false;

            dgvProducts.ClearSelection();
        }

        // CLEAR BUTTON
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }
    }
}
