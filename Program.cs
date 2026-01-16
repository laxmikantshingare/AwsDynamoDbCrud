//// See https://aka.ms/new-console-template for more information

using AWSDynamoDBCrud.Services;
using AWSDynamoDBCrud.Models;


class Program
{
    static async Task Main(string[] args)
    {
        try
        {
            Console.WriteLine("Starting AWS DynamoDB CRUD operations...");
            var service = new DynamoService();

            var user = new DynamoUser
            {
                UserId = Guid.NewGuid().ToString(),
                Name = "Laxmikant",
                Email = "laxmikant@example.com",
                Age = 35
            };

            Console.WriteLine("User create: " + user.Name +" " + user.UserId);

            Console.WriteLine("CRUD operations started.. Press any key to continue..");
            Console.ReadLine();

            // CREATE
            await service.CreateUserAsync(user);
            Console.WriteLine("User created..Press any key to continue..");
            Console.ReadLine();

            // READ
            var fetchedUser = await service.GetUserAsync(user.UserId);
            Console.WriteLine($"Fetched User: {fetchedUser.Name}");
            Console.WriteLine("Press any key to continue.. ");
            Console.ReadLine();

            // UPDATE
            fetchedUser.Age = 33;
            await service.UpdateUserAsync(fetchedUser);
            Console.WriteLine("User updated..Press any key to continue.. ");
            Console.ReadLine();

            // DELETE
            await service.DeleteUserAsync(user.UserId);
            Console.WriteLine("User deleted..Press any key to continue.. ");
            Console.ReadLine();

            Console.WriteLine("CRUD operations completed.");
            Console.ReadLine();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
            return;
        }
       
    }
}


