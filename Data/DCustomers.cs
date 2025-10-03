using Entity;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Data
{
    public class DCustomers
    {
        public void Create(Customers customers)
        {
            using (SqlConnection conn = new SqlConnection(Constant._connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_insert_customer", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@name", customers.Name);
                cmd.Parameters.AddWithValue("@address", (object)customers.Address ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@phone", (object)customers.Phone ?? DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Customers> Read()
        {
            var customersList = new List<Customers>();

            using (SqlConnection conn = new SqlConnection(Constant._connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_list_customers", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var customers = new Customers
                        {
                            CustomerID = reader.GetInt32(reader.GetOrdinal("customer_id")),
                            Name = reader.GetString(reader.GetOrdinal("name")),
                            Address = reader.GetString(reader.GetOrdinal("address")),
                            Phone = reader.GetInt32(reader.GetOrdinal("phone")),
                            Active = reader.GetBoolean(reader.GetOrdinal("active"))
                        };

                        customersList.Add(customers);
                    }
                }
            }

            return customersList;
        }

        public void Update(Customers customers)
        {
            using (SqlConnection conn = new SqlConnection(Constant._connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_update_customer", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@customer_id", customers.CustomerID);
                cmd.Parameters.AddWithValue("@name", customers.Name);
                cmd.Parameters.AddWithValue("@address", (object)customers.Address ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@phone", (object)customers.Phone ?? DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(Customers customers)
        {
            using (SqlConnection conn = new SqlConnection(Constant._connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_delete_customer", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@customer_id", customers.CustomerID);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
