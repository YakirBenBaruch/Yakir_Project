using MySql.Data.MySqlClient;

namespace Yakir_Project
{
    public class Pokemon
    {
        public int pokemonId { get; set; }
        public string pokemonName { get; set; }
        public string pokemonType { get; set; }
        public string pokemonColor { get; set; }
        public int customerId { get; set; }

        public string msg = "";

        private string connectionString = "server=localhost;user id=root;password=josh17rog;database=yakir_p";
            

        public async Task INSERT()
        {
            try
            {
                MySqlConnection con = new MySqlConnection();
                con.ConnectionString = connectionString;
                await con.OpenAsync();

                string sql = "INSERT INTO `pokémon` (`Pokémon_Name`, `Pokémon_type`, `Pokémon_Color`, customer_Id) VALUES (@name, @type, @color, @customerId)";

                MySqlCommand cmd = new MySqlCommand();
                cmd.Connection = con;
                cmd.CommandText = sql;

                cmd.Parameters.AddWithValue("@name", pokemonName);
                cmd.Parameters.AddWithValue("@type", pokemonType);
                cmd.Parameters.AddWithValue("@color", pokemonColor);
                cmd.Parameters.AddWithValue("@customerId", customerId);

                await cmd.ExecuteNonQueryAsync();

                msg = "Pokemon Inserted Successfully";

                con.Close();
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
                MySqlConnection con = new MySqlConnection();
                con.ConnectionString = connectionString;
                await con.OpenAsync();

                string sql = "DELETE FROM `pokémon` WHERE `pokémon_Id` = @id";

                MySqlCommand cmd = new MySqlCommand();
                cmd.Connection = con;
                cmd.CommandText = sql;

                cmd.Parameters.AddWithValue("@id", pokemonId);

                int rows = await cmd.ExecuteNonQueryAsync();

                if (rows > 0)
                {
                    msg = "Pokemon Deleted Successfully";
                }
                else
                {
                    msg = "Pokemon Not Found";
                }

                con.Close();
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
                MySqlConnection con = new MySqlConnection();
                con.ConnectionString = connectionString;
                await con.OpenAsync();

                string sql = "UPDATE `pokémon` SET `Pokémon_Name` = @name, `Pokémon_type` = @type, `Pokémon_Color` = @color, customer_Id = @customerId WHERE `pokémon_Id` = @id";

                MySqlCommand cmd = new MySqlCommand();
                cmd.Connection = con;
                cmd.CommandText = sql;

                cmd.Parameters.AddWithValue("@id", pokemonId);
                cmd.Parameters.AddWithValue("@name", pokemonName);
                cmd.Parameters.AddWithValue("@type", pokemonType);
                cmd.Parameters.AddWithValue("@color", pokemonColor);
                cmd.Parameters.AddWithValue("@customerId", customerId);

                await cmd.ExecuteNonQueryAsync();

                msg = "Update Completed";

                con.Close();
            }

            catch (Exception ex)
            {
                msg = ex.Message;
            }
        }
    }
}