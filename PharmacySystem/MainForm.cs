using System;
using System.Windows.Forms;

namespace PharmacySystem
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            // Optional: set up any runtime state here
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void btnMedicines_Click(object sender, EventArgs e)
        {
            try
            {
                using (var f = new MedicinesForm())
                {
                    f.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to open Medicines window: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            try
            {
                using (var f = new SalesForm())
                {
                    f.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to open Sales window: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            try
            {
                using (var f = new ReportsForm())
                {
                    f.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to open Reports window: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
