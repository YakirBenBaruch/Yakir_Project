using MySql.Data.MySqlClient;

namespace Yakir_Project
{
    public class Customer
    {
        public int customerId { get; set; }
        public string customerName { get; set; } = "";
        public string customerEmail { get; set; } = "";
        public string customerPassword { get; set; } = "";

        public string msg = "";

        private string connectionString = "server=localhost;user id=root;password=josh17rog;database=yakir_p";

        public async Task INSERT()
        {
            try
            {
                MySqlConnection con = new MySqlConnection(connectionString);
                await con.OpenAsync();

                string sql = "INSERT INTO customer (customer_Name, customer_Email, customer_Password) VALUES (@name, @email, @password)";

                MySqlCommand cmd = new MySqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@name", customerName);
                cmd.Parameters.AddWithValue("@email", customerEmail);
                cmd.Parameters.AddWithValue("@password", customerPassword);

                int x = await cmd.ExecuteNonQueryAsync();

                if (x > 0)
                {
                    msg = "Customer Inserted Successfully";
                }
                else
                {
                    msg = "Data Not Inserted";
                }
            }

            catch (Exception ex)
            {
                msg = ex.Message;
            }
        }

        public async Task UPDATE()
        {
            try
            {
                MySqlConnection con = new MySqlConnection(connectionString);
                await con.OpenAsync();

                string sql = "UPDATE customer SET customer_Name = @name, customer_Email = @email, customer_Password = @password WHERE customer_Id = @id";

                using MySqlCommand cmd = new MySqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@id", customerId);
                cmd.Parameters.AddWithValue("@name", customerName);
                cmd.Parameters.AddWithValue("@email", customerEmail);
                cmd.Parameters.AddWithValue("@password", customerPassword);

                int x = await cmd.ExecuteNonQueryAsync();

                if (x > 0)
                {
                    msg = "Customer Updated Successfully";
                }
                else
                {
                    msg = "Customer Not Updated";
                }
            }

            catch (Exception ex)
            {
                msg = ex.Message;
            }
        }

        public async Task DELETE()
        {
            try
            {
                MySqlConnection con = new MySqlConnection(connectionString);
                await con.OpenAsync();

                string sql = "DELETE FROM customer WHERE customer_Id = @id";

                MySqlCommand cmd = new MySqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@id", customerId);

                int x = await cmd.ExecuteNonQueryAsync();

                if (x > 0)
                {
                    msg = "Customer Deleted Successfully";
                }
                else
                {
                    msg = "Customer Not Deleted";
                }
            }

            catch (Exception ex)
            {
                msg = ex.Message;
            }
        }

        public async Task<List<Customer>> GetCustomer()
        {
            List<Customer> customers = new List<Customer>();

            try
            {
                MySqlConnection con = new MySqlConnection();
                con.ConnectionString = connectionString;

                await con.OpenAsync();

                string sql = "SELECT customer_Id, customer_Name, customer_Email FROM customer";

                MySqlCommand cmd = new MySqlCommand();

                cmd.Connection = con;
                cmd.CommandText = sql;

                var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    Customer c = new Customer();

                    c.customerId = reader.GetInt32(0);
                    c.customerName = reader["customer_Name"].ToString();
                    c.customerEmail = reader["customer_Email"].ToString();

                    customers.Add(c);
                }

                reader.Close();
                con.Close();

                msg = "Customers Loaded Successfully";
            }

            catch (Exception ex)
            {
                msg = ex.Message;
            }

            return customers;
        }

        public async Task<bool> SELECT()
        {
            try
            {
                using MySqlConnection con = new MySqlConnection(connectionString);

                await con.OpenAsync();

                string sql = "SELECT customer_Id, customer_Name FROM customer WHERE customer_Email = @email AND customer_Password = @password";

                MySqlCommand cmd = new MySqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@email", customerEmail);
                cmd.Parameters.AddWithValue("@password", customerPassword);

                var reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    customerId = reader.GetInt32(0);
                    customerName = reader["customer_Name"].ToString();

                    msg = "Login Successfully";

                    reader.Close();
                    con.Close();

                    return true;
                }

                else
                {
                    msg = "Incorrect email or password";

                    reader.Close();
                    con.Close();

                    return false;
                }
            }

            catch (Exception ex)
            {
                msg = ex.Message;

                return false;
            }
        }
    }
}