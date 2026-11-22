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

        private string connectionString =
            "server=localhost;user id=root;password=josh17rog;database=yakir_p";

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
                    msg = "Customer Inserted Successfully";
                else
                    msg = "Data Not Inserted";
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
                    msg = "Customer Updated Successfully";
                else
                    msg = "Customer Not Updated";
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
                    msg = "Customer Deleted Successfully";
                else
                    msg = "Customer Not Deleted";
            }
            catch (Exception ex)
            {
                msg = ex.Message;
            }
        }

        public async Task<List<Customer>> GetAll()
        {
            List<Customer> list = new List<Customer>();

            try
            {
                using MySqlConnection con = new MySqlConnection(connectionString);
                await con.OpenAsync();

                string sql = "SELECT customer_Id, customer_Name, customer_Email, customer_Password FROM customer";

                using MySqlCommand cmd = new MySqlCommand(sql, con);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    Customer c = new Customer();
                    c.customerId = reader.GetInt32(0);
                    c.customerName = reader.GetString(1);
                    c.customerEmail = reader.GetString(2);
                    c.customerPassword = reader.GetString(3);

                    list.Add(c);
                }

                msg = "Customers Loaded Successfully";
            }
            catch (Exception ex)
            {
                msg = ex.Message;
            }

            return list;
        }
    }
}
