using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace PharmacySystem
{
    public partial class MedicinesForm : Form
    {
        private readonly DatabaseHelper db = new DatabaseHelper();

        public MedicinesForm()
        {
            InitializeComponent();
        }

        private void MedicinesForm_Load(object sender, EventArgs e)
        {
            LoadAll();
        }

        private void LoadAll()
        {
            dgvMedicines.DataSource = db.GetAllMedicines();
        }

        private void btnViewAll_Click(object sender, EventArgs e) => LoadAll();

        private void btnSearch_Click(object sender, EventArgs e)
        {
            dgvMedicines.DataSource = db.SearchMedicine(txtSearch.Text.Trim());
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtCategory.Text) ||
                !decimal.TryParse(txtPrice.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price) ||
                !int.TryParse(txtQuantity.Text, out int qty))
            {
                MessageBox.Show("Please provide valid Name, Category, Price and Quantity.");
                return;
            }

            try
            {
                db.AddMedicine(txtName.Text.Trim(), txtCategory.Text.Trim(), price, qty);
                MessageBox.Show("Medicine added.");
                ClearAddFields();
                LoadAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to add medicine: " + ex.Message);
            }
        }

        private void ClearAddFields()
        {
            txtName.Text = "";
            txtCategory.Text = "";
            txtPrice.Text = "";
            txtQuantity.Text = "";
        }

        private void btnUpdateStock_Click(object sender, EventArgs e)
        {
            if (dgvMedicines.CurrentRow == null) { MessageBox.Show("Select a medicine first."); return; }

            int id = Convert.ToInt32(dgvMedicines.CurrentRow.Cells["MedicineID"].Value);
            string input = Microsoft.VisualBasic.Interaction.InputBox("Enter new stock quantity:", "Update Stock", "0");
            if (!int.TryParse(input, out int newQty))
            {
                MessageBox.Show("Invalid quantity.");
                return;
            }

            try
            {
                db.UpdateStock(id, newQty);
                MessageBox.Show("Stock updated.");
                LoadAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update stock: " + ex.Message);
            }
        }
    }
}
