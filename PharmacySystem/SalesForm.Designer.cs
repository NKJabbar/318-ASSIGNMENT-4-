namespace PharmacySystem
{
    partial class SalesForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvMedicines;
        private System.Windows.Forms.NumericUpDown nudQty;
        private System.Windows.Forms.Button btnRecord;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.Button btnRefresh;

        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.dgvMedicines = new System.Windows.Forms.DataGridView();
            this.nudQty = new System.Windows.Forms.NumericUpDown();
            this.btnRecord = new System.Windows.Forms.Button();
            this.lblQty = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedicines)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQty)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvMedicines
            // 
            this.dgvMedicines.Location = new System.Drawing.Point(12, 12);
            this.dgvMedicines.MultiSelect = false;
            this.dgvMedicines.Name = "dgvMedicines";
            this.dgvMedicines.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMedicines.Size = new System.Drawing.Size(640, 260);
            this.dgvMedicines.TabIndex = 4;
            // 
            // nudQty
            // 
            this.nudQty.Location = new System.Drawing.Point(88, 293);
            this.nudQty.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudQty.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudQty.Name = "nudQty";
            this.nudQty.Size = new System.Drawing.Size(120, 20);
            this.nudQty.TabIndex = 3;
            this.nudQty.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnRecord
            // 
            this.btnRecord.Location = new System.Drawing.Point(285, 285);
            this.btnRecord.Name = "btnRecord";
            this.btnRecord.Size = new System.Drawing.Size(120, 30);
            this.btnRecord.TabIndex = 2;
            this.btnRecord.Text = "Record Sale";
            this.btnRecord.Click += new System.EventHandler(this.btnRecord_Click);
            // 
            // lblQty
            // 
            this.lblQty.Location = new System.Drawing.Point(12, 295);
            this.lblQty.Name = "lblQty";
            this.lblQty.Size = new System.Drawing.Size(70, 20);
            this.lblQty.TabIndex = 1;
            this.lblQty.Text = "Quantity:";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(469, 285);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(120, 30);
            this.btnRefresh.TabIndex = 0;
            this.btnRefresh.Text = "Refresh List";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // SalesForm
            // 
            this.ClientSize = new System.Drawing.Size(664, 330);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.lblQty);
            this.Controls.Add(this.btnRecord);
            this.Controls.Add(this.nudQty);
            this.Controls.Add(this.dgvMedicines);
            this.Name = "SalesForm";
            this.Text = "Record Sale";
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedicines)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQty)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
