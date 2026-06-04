using System.Data.SqlClient;
using System.Data;

namespace BD_P
{
    public class DatabaseHelper
    {
        private string connectionString = "Server=.;Database=s_2;Trusted_Connection=True;";

        public DataTable GetUserByLoginAndPassword(string login, string password)
        {
            string query = @"
                SELECT ID_Users, Login_users, Parol_users, Worker, Client 
                FROM Users 
                WHERE Login_users = @login AND Parol_users = @password";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@password", password);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable result = new DataTable();
                    adapter.Fill(result);
                    return result;
                }
            }
        }

        public DataTable GetWorkerInfo(int workerId)
        {
            // Исправленный запрос без таблицы Posts
            string query = @"
                SELECT ID_Worker, full_name_worker, post_worker, age_worker, gender
                FROM Workers 
                WHERE ID_Worker = @workerId";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@workerId", workerId);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable result = new DataTable();
                    adapter.Fill(result);
                    return result;
                }
            }
        }

        public DataTable GetClientInfo(int clientId)
        {
            string query = "SELECT * FROM Clients WHERE ID_Client = @clientId";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@clientId", clientId);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable result = new DataTable();
                    adapter.Fill(result);
                    return result;
                }
            }
        }
    }
}