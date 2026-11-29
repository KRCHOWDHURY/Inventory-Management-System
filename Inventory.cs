
using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace InventoryManagement
{
    public class Inventory
    {
        private readonly string connectionString =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=InventoryDB;Integrated Security=True;TrustServerCertificate=True";

        public BindingList<Product> Items { get; } =
            new BindingList<Product>();

        public void Load()
        {
            Items.Clear();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Products";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string id = reader["Id"].ToString();
                            string name = reader["Name"].ToString();
                            decimal price = Convert.ToDecimal(reader["Price"]);
                            int quantity = Convert.ToInt32(reader["Quantity"]);
                            string type = reader["Type"].ToString();

                            Product p;

                            if (type == "Perishable")
                            {
                                DateTime expiry =
                                    Convert.ToDateTime(reader["ExpiryDate"]);

                                p = new PerishableProduct(
                                    id, name, price, quantity, expiry);
                            }
                            else
                            {
                                p = new GeneralProduct(
                                    id, name, price, quantity);
                            }

                            Items.Add(p);
                        }
                    }
                }
            }
        }

        public Product Find(string id)
        {
            return Items.FirstOrDefault(
                p => p.Id == id.Trim().ToUpper());
        }

        public void Add(Product p)
        {
            if (Find(p.Id) != null)
                throw new InvalidOperationException(
                    "A product with ID " + p.Id + " already exists.");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Products
                    (Id, Name, Price, Quantity, Type, ExpiryDate)
                    VALUES
                    (@Id, @Name, @Price, @Quantity, @Type, @ExpiryDate)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    AddParameters(cmd, p);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            Items.Add(p);
        }

        public void Update(Product p)
        {
            Product old = Find(p.Id);

            if (old == null)
                throw new InvalidOperationException(
                    "Product " + p.Id + " was not found.");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Products
                    SET Name = @Name,
                        Price = @Price,
                        Quantity = @Quantity,
                        Type = @Type,
                        ExpiryDate = @ExpiryDate
                    WHERE Id = @Id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    AddParameters(cmd, p);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            Items[Items.IndexOf(old)] = p;
        }

        public void Remove(string id)
        {
            Product p = Find(id);

            if (p == null)
                throw new InvalidOperationException(
                    "Product " + id + " was not found.");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Products WHERE Id = @Id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.VarChar, 20).Value =
                        id.Trim().ToUpper();

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            Items.Remove(p);
        }

        private void AddParameters(SqlCommand cmd, Product p)
        {
            cmd.Parameters.Add("@Id", SqlDbType.VarChar, 20).Value = p.Id;

            cmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value =
                p.Name;

            cmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = p.Price;
            cmd.Parameters["@Price"].Precision = 10;
            cmd.Parameters["@Price"].Scale = 2;

            cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value =
                p.Quantity;

            cmd.Parameters.Add("@Type", SqlDbType.VarChar, 20).Value =
                p.Type;

            PerishableProduct perishable = p as PerishableProduct;

            cmd.Parameters.Add("@ExpiryDate", SqlDbType.Date).Value =
                perishable == null
                    ? (object)DBNull.Value
                    : perishable.ExpiryDate.Date;
        }

        public decimal TotalValue
        {
            get { return Items.Sum(p => p.StockValue); }
        }
    }
}
