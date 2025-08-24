using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace PharmacySystem
{
    public partial class ReportsForm : Form
    {
        private readonly string connectionString =
            "Data Source=DESKTOP-14VS4A8\\SQLEXPRESS;Initial Catalog=PharmacyDB;Integrated Security=True;TrustServerCertificate=True";
        
        public ReportsForm()
        {
            InitializeComponent();
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void LoadReport()
        {
            string query = @"
        SELECT 
            m.MedicineID,
            m.Name,
            ISNULL(SUM(s.QuantitySold), 0) AS TotalSold,
            m.Quantity AS RemainingStock,
            m.Price,
            ISNULL(SUM(s.QuantitySold), 0) * ISNULL(m.Price, 0) AS RevenueEstimate
        FROM Medicines m
        LEFT JOIN Sales s ON m.MedicineID = s.MedicineID
        GROUP BY m.MedicineID, m.Name, m.Quantity, m.Price
        ORDER BY TotalSold DESC, m.MedicineID;";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open(); //  force open the connection

                    using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        if (dt.Rows.Count == 0)
                            MessageBox.Show("No data returned — check if Medicines/Sales tables have rows.");

                        dgvReport.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading report: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadReport();
        }
    }
}
