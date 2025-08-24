using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

public class DatabaseHelper
{
    private readonly string pharmacyConn;

    public DatabaseHelper()
    {
        pharmacyConn = ConfigurationManager.ConnectionStrings["PharmacyDB"].ConnectionString;
    }

    public void AddMedicine(string name, string category, decimal price, int quantity)
    {
        using (var conn = new SqlConnection(pharmacyConn))
        using (var cmd = new SqlCommand("AddMedicine", conn))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Name", name);
            cmd.Parameters.AddWithValue("@Category", category);
            cmd.Parameters.AddWithValue("@Price", price);
            cmd.Parameters.AddWithValue("@Quantity", quantity);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }

    public DataTable GetAllMedicines()
    {
        using (var conn = new SqlConnection(pharmacyConn))
        using (var cmd = new SqlCommand("GetAllMedicines", conn))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            using (var adapter = new SqlDataAdapter(cmd))
            {
                var dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }
    }

    public DataTable SearchMedicine(string term)
    {
        using (var conn = new SqlConnection(pharmacyConn))
        using (var cmd = new SqlCommand("SearchMedicine", conn))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SearchTerm", term);
            using (var adapter = new SqlDataAdapter(cmd))
            {
                var dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }
    }

    public void UpdateStock(int medicineId, int quantity)
    {
        using (var conn = new SqlConnection(pharmacyConn))
        using (var cmd = new SqlCommand("UpdateStock", conn))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MedicineID", medicineId);
            cmd.Parameters.AddWithValue("@Quantity", quantity);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }

    public void RecordSale(int medicineId, int qtySold, DateTime? saleDate = null)
    {
        using (var conn = new SqlConnection(pharmacyConn))
        using (var cmd = new SqlCommand("RecordSale", conn))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MedicineID", medicineId);
            cmd.Parameters.AddWithValue("@QuantitySold", qtySold);
            // pass DB null or value depending
            if (saleDate.HasValue)
                cmd.Parameters.AddWithValue("@SaleDate", saleDate.Value);
            else
                cmd.Parameters.AddWithValue("@SaleDate", DBNull.Value);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

    }
}
