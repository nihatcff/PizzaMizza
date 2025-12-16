using Microsoft.Data.SqlClient;
using System.Data;

namespace PizzaMizza;

internal class Program
{
    static void Main(string[] args)
    {
        using SqlConnection connection = new SqlConnection("Server=localhost\\SQLEXPRESS;Database=PizzaMizzaDB;Trusted_Connection=true;TrustServerCertificate=true");

        connection.Open();
        Console.WriteLine("Welcome to PizzaMizza :) ");
    start:
        Console.Write("Please make your choice: \n1. Get All Pizzas \n2. Add Pizza\n3. Delete Pizza\n0. Exit \nChoice: ");
        string? choice = Console.ReadLine();
        Console.Clear();
        switch (choice)
        {
            case "1":
                GetAllPizzas(connection);
                break;
            case "2":
            nameSet:
                Console.Write("Enter the name of new Pizza: ");
                string? name = Console.ReadLine();
                if (name == null || name.Length < 3)
                {
                    Console.WriteLine("Please enter valid name.");
                    goto nameSet;
                }

            priceSet:
                Console.Write("Enter the price: ");
                string? priceParse = Console.ReadLine();
                var isParsed = decimal.TryParse(priceParse, out decimal price);
                if (!isParsed || price < 0)
                {
                    Console.WriteLine("Please enter valid price");
                    goto priceSet;
                }

            ingredientSet:
                Console.Write("Enter the amount of ingredients: ");
                string? ingredientParse = Console.ReadLine();
                bool isParsedIngredient = int.TryParse(ingredientParse, out int ingredient);

                if (!isParsedIngredient || price < 0)
                {
                    Console.WriteLine("Please enter valid amount of ingredients");
                    goto ingredientSet;
                }

                SqlCommand addCommand = new SqlCommand($"INSERT INTO Menu VALUES ('{name}',{price},{ingredient})", connection);

                var insertResult = addCommand.ExecuteNonQuery();
                if (insertResult == 0)
                {
                    Console.WriteLine("There was a problem!");
                }
                else
                {
                    Console.WriteLine("Pizza is added successfully!\n");
                    goto start;
                }

                break;
            case "3":
            delete:
                GetAllPizzas(connection);
                
                Console.Write("Please enter an ID of a Pizza to be removed: ");
            idSet:
                string? idParse = Console.ReadLine();
                bool isParsedID = int.TryParse(idParse, out int id);

                if(!isParsedID || id < 0)
                {
                    Console.Write("Enter correct ID: ");
                    goto idSet;
                }

                SqlCommand deleteCommand = new SqlCommand($"DELETE FROM Menu WHERE Id= {id}", connection);
                var deletePizza = deleteCommand.ExecuteNonQuery();
                
                if (deletePizza == 0)
                {
                    Console.WriteLine("There is no Pizza with corresponding ID");
                    goto delete;
                }
                else
                {
                    Console.WriteLine("Pizza removed successfully from Menu");
                    goto start;
                }

            case "0":
                goto end;

            default:
                Console.WriteLine("Enter correct value!");
                break;
        }
        goto start;
        end: Console.WriteLine("See you again :)");
    }

    private static void GetAllPizzas(SqlConnection connection)
    {
        SqlCommand getCommand = new SqlCommand("SELECT * FROM Menu", connection);
        SqlDataAdapter adapter = new SqlDataAdapter(getCommand);
        DataSet getAll = new();
        adapter.Fill(getAll);
        foreach (DataRow row in getAll.Tables[0].Rows)
        {
            Console.WriteLine($"{row["Id"]} - {row["Name"]}, {row["Price"]}$, {row["IngredientsCount"]} ingredients");
        }
        Console.WriteLine("");
        return;
    }
}
