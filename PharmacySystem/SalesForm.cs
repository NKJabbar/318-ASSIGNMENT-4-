using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PharmacySystem
{
    public partial class SalesForm : Form
    {
        private readonly DatabaseHelper db = new DatabaseHelper();

        public SalesForm()
        {
            InitializeComponent();
        }

        private void SalesForm_Load(object sender, EventArgs e)
        {
            LoadMedicines();
        }

        private void LoadMedicines()
        {
            dgvMedicines.DataSource = db.GetAllMedicines();
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadMedicines();

        private void btnRecord_Click(object sender, EventArgs e)
        {
            if (dgvMedicines.CurrentRow == null) { MessageBox.Show("Select a medicine."); return; }

            int id = Convert.ToInt32(dgvMedicines.CurrentRow.Cells["MedicineID"].Value);
            int qty = (int)nudQty.Value;

            // optional: pass a sale date (null -> stored proc uses GETDATE())
            DateTime? saleDate = null;

            try
            {
                db.RecordSale(id, qty, saleDate);
                MessageBox.Show("Sale recorded.");
                LoadMedicines();
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show("Database error: " + sqlEx.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
