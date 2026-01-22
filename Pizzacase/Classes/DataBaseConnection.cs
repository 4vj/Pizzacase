using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;

namespace Pizzacase.Classes
{
    public sealed class DatabaseConnection
    {
        private static readonly DatabaseConnection instance = new DatabaseConnection();
        private readonly MySqlConnection connection;

        private DatabaseConnection()
        {
            string connectionString = "server=localhost;user=root;password=;database=casus_pizza";
            connection = new MySqlConnection(connectionString);
            connection.Open();
            if (connection.State == ConnectionState.Open)
            {
                Console.WriteLine("Connection opened successfully");
            }
        }

        public static DatabaseConnection Instance => instance;

        public MySqlConnection GetConnection()
        {
            return connection;
        }

        public List<string> GetAvailablePizzas()
        {
            List<string> pizzas = new List<string>();

            string query = "SELECT Name FROM pizzas";
            MySqlCommand command = new MySqlCommand(query, connection);

            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    pizzas.Add(reader.GetString("Name"));
                }
            }

            return pizzas;
        }

        public int GetPizzaIdByName(string pizzaName)
        {
            string query = "SELECT PizzaID FROM pizzas WHERE Name = @Name";
            MySqlCommand command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@Name", pizzaName);

            int pizzaId = -1; // Default value if not found

            try
            {
                object result = command.ExecuteScalar();
                if (result != null)
                {
                    pizzaId = Convert.ToInt32(result);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error retrieving pizza ID: " + ex.Message);
            }

            return pizzaId;
        }

        public void DeleteOrderFromDatabase(int orderId)
        {
            // Prepare SQL statement
            string sql = "DELETE FROM orders WHERE OrderID = @OrderID";
            MySqlCommand command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@OrderID", orderId);

            // Execute SQL command to delete order
            try
            {
                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error deleting order from database: " + ex.Message);
            }
        }
        public List<string> GetAvailableToppingsForPizza(int pizzaId)
        {
            List<string> toppings = new List<string>();

            string query = @"SELECT t.Name
                     FROM toppings t
                     INNER JOIN pizza_toppings pt ON t.ToppingID = pt.ToppingID
                     WHERE pt.PizzaID = @PizzaID";
            MySqlCommand command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@PizzaID", pizzaId);

            try
            {
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        toppings.Add(reader.GetString("Name"));
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error retrieving toppings for pizza: " + ex.Message);
            }

            return toppings;
        }
    }
}
