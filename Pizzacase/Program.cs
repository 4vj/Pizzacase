using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using Pizzacase.Classes;
using Pizzacase.Interfaces;
using System.Security.Cryptography;

namespace Pizzacase
{
    class Program
    {
        static void Main(string[] args)
        {
            
            Console.WriteLine("Choose communication protocol:");
            Console.WriteLine("1. TCP");
            Console.WriteLine("2. UDP");
            Console.Write("Enter your choice (1 or 2): ");
            int protocolChoice = Convert.ToInt32(Console.ReadLine());

            ICommunicationStrategy communicationStrategy;

            if (protocolChoice == 1)
            {
                communicationStrategy = new TCPCommunicationStrategy();
            }
            else if (protocolChoice == 2)
            {
                communicationStrategy = new UDPCommunicationStrategy();
            }
            else
            {
                Console.WriteLine("Invalid choice. Exiting.");
                return;
            }

            // Establish database connection
            DatabaseConnection dbConnection = DatabaseConnection.Instance;
            MySqlConnection connection = dbConnection.GetConnection();

            // Select pizzas
            Console.WriteLine("Welcome to Pizzacase!");

            // List to store selected pizzas
            List<Tuple<int, string>> selectedPizzasWithToppings = new List<Tuple<int, string>>();

            while (true)
            {
                // Retrieve available pizzas from the database
                List<string> availablePizzas = dbConnection.GetAvailablePizzas();

                // Display available pizzas to the user
                Console.WriteLine("Available Pizzas:");
                for (int i = 0; i < availablePizzas.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {availablePizzas[i]}");
                }
                Console.WriteLine();

                // Prompt user to select a pizza
                Console.Write("Enter pizza number to order (-1 to retrieve orders, 0 to finish selecting pizzas): ");
                int pizzaChoice = Convert.ToInt32(Console.ReadLine());

                if (pizzaChoice == -1)
                {
                    RetrieveOrdersFromDatabase();
                    return;
                }
                else if (pizzaChoice == 0)
                {
                    break;
                }

                // Get selected pizza details
                string selectedPizzaName = availablePizzas[pizzaChoice - 1];
                int selectedPizzaId = dbConnection.GetPizzaIdByName(selectedPizzaName);

                // Prompt user to select a topping
                List<string> availableToppings = dbConnection.GetAvailableToppingsForPizza(selectedPizzaId);
                Console.WriteLine("Available Toppings:");
                for (int i = 0; i < availableToppings.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {availableToppings[i]}");
                }
                Console.WriteLine();
                Console.Write("Enter topping number to add to your pizza (0 for no topping): ");
                int toppingChoice = Convert.ToInt32(Console.ReadLine());
                string selectedToppingName = toppingChoice == 0 ? null : availableToppings[toppingChoice - 1];

                // Add selected pizza and topping to the list
                selectedPizzasWithToppings.Add(new Tuple<int, string>(selectedPizzaId, selectedToppingName));
            }

            // Get customer details
            Console.WriteLine("Enter customer details:");

            string name;
            do
            {
                Console.Write("Name: ");
                name = Console.ReadLine();
                if (!InputValidation.IsValidName(name))
                {
                    Console.WriteLine("Invalid name. Please enter a valid name.");
                }
            } while (!InputValidation.IsValidName(name));

            string address;
            do
            {
                Console.Write("Address: ");
                address = Console.ReadLine();
                if (!InputValidation.IsValidAddress(address))
                {
                    Console.WriteLine("Invalid address. Please enter a valid address.");
                }
            } while (!InputValidation.IsValidAddress(address));

            string city;
            do
            {
                Console.Write("City: ");
                city = Console.ReadLine();
                if (!InputValidation.IsValidCity(city))
                {
                    Console.WriteLine("Invalid city. Please enter a valid city.");
                }
            } while (!InputValidation.IsValidCity(city));

            string postalCode;
            do
            {
                Console.Write("Postal Code: ");
                postalCode = Console.ReadLine();
                if (!InputValidation.IsValidPostalCode(postalCode))
                {
                    Console.WriteLine("Invalid postal code. Please enter a valid postal code.");
                }
            } while (!InputValidation.IsValidPostalCode(postalCode));

            // Save orders to database
            foreach (var tuple in selectedPizzasWithToppings)
            {
                int pizzaId = tuple.Item1;
                string toppingName = tuple.Item2;
                SaveOrderToDatabase(pizzaId, toppingName, name, address, city, postalCode);
            }
        }

        static void SaveOrderToDatabase(int pizzaId, string toppingName, string customerName, string address, string city, string postalCode)
        {
            // Establish database connection
            DatabaseConnection dbConnection = DatabaseConnection.Instance;
            MySqlConnection connection = dbConnection.GetConnection();

            // Prepare SQL statement for inserting customer details
            string customerSql = "INSERT INTO customers (Name, Address, City, PostalCode, OrderDateTime) " +
                                 "VALUES (@Name, @Address, @City, @PostalCode, NOW())";
            MySqlCommand customerCommand = new MySqlCommand(customerSql, connection);
            customerCommand.Parameters.AddWithValue("@Name", customerName);
            customerCommand.Parameters.AddWithValue("@Address", address);
            customerCommand.Parameters.AddWithValue("@City", city);
            customerCommand.Parameters.AddWithValue("@PostalCode", postalCode);

            // Execute SQL command to insert customer details
            try
            {
                customerCommand.ExecuteNonQuery();
                Console.WriteLine("Customer details saved to database.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error saving customer details to database: " + ex.Message);
                return; // Exit method if there's an error
            }

            // Get the last inserted customer ID
            long customerId = customerCommand.LastInsertedId;

            // Prepare SQL statement for inserting order details
            string orderSql = "INSERT INTO orders (CustomerID, PizzaID, PizzaToppings, OrderDateTime) " +
                              "VALUES (@CustomerID, @PizzaID, @PizzaToppings, NOW())";
            MySqlCommand orderCommand = new MySqlCommand(orderSql, connection);
            orderCommand.Parameters.AddWithValue("@CustomerID", customerId);
            orderCommand.Parameters.AddWithValue("@PizzaID", pizzaId);
            orderCommand.Parameters.AddWithValue("@PizzaToppings", toppingName);

            // Execute SQL command to insert order details
            try
            {
                orderCommand.ExecuteNonQuery();
                Console.WriteLine("Order saved to database.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error saving order to database: " + ex.Message);
            }
        }
        static void RetrieveOrdersFromDatabase()
        {
            // Establish database connection
            DatabaseConnection dbConnection = DatabaseConnection.Instance;
            MySqlConnection connection = dbConnection.GetConnection();

            // Prepare SQL statement
            string sql = "SELECT orders.OrderID, " +
                         "customers.Name AS CustomerName, customers.Address, customers.City, customers.PostalCode, " +
                         "pizzas.Name AS PizzaName, pizzas.Price AS PizzaPrice, " +
                         "orders.PizzaToppings, orders.OrderDateTime " +
                         "FROM orders " +
                         "JOIN customers ON orders.CustomerID = customers.CustomerID " +
                         "JOIN pizzas ON orders.PizzaID = pizzas.PizzaID";
            MySqlCommand command = new MySqlCommand(sql, connection);

            // Execute SQL command and read results
            try
            {
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int orderId = reader.GetInt32("OrderID");
                        string customerName = reader.GetString("CustomerName");
                        string address = reader.GetString("Address");
                        string city = reader.GetString("City");
                        string postalCode = reader.GetString("PostalCode");
                        string pizzaName = reader.GetString("PizzaName");
                        decimal pizzaPrice = reader.GetDecimal("PizzaPrice");
                        string pizzaToppings = reader.GetString("PizzaToppings");
                        DateTime orderDateTime = reader.GetDateTime("OrderDateTime");

                        Console.WriteLine($"OrderID: {orderId}");
                        Console.WriteLine($"Customer: {customerName}");
                        Console.WriteLine($"Address: {address}, {city}, {postalCode}");
                        Console.WriteLine($"Pizza: {pizzaName}, Price: {pizzaPrice}");
                        Console.WriteLine($"Toppings: {pizzaToppings}");
                        Console.WriteLine($"Order Date/Time: {orderDateTime}");
                        Console.WriteLine("---------------------------------------------");
                    }
                }

                // Prompt user to mark orders as done
                Console.WriteLine("Enter the order IDs of the orders to mark as done (separated by commas), or 0 to exit:");
                string input = Console.ReadLine();
                string[] selectedOrderIds = input.Split(',');

                foreach (string orderIdString in selectedOrderIds)
                {
                    if (int.TryParse(orderIdString.Trim(), out int orderId))
                    {
                        if (orderId == 0)
                        {
                            break; // Exit if user enters 0
                        }

                        // Delete order from database
                        dbConnection.DeleteOrderFromDatabase(orderId);

                        Console.WriteLine($"Order {orderId} marked as done.");
                    }
                    else
                    {
                        Console.WriteLine($"Invalid input: {orderIdString}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error retrieving orders from database: " + ex.Message);
            }
        }
    }
}
