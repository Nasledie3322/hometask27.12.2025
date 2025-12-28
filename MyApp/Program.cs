using Domain;

class Program
{
    static void Main()
    {
        var gameService = new GameService();
        var platformService = new PlatformService();
        var userService = new UserService();

        while (true)
        {
            Console.WriteLine("\n1.Add User");
            Console.WriteLine("2.Show Users");
            Console.WriteLine("3.Update User Phone");
            Console.WriteLine("4.Delete User");

            Console.WriteLine("5.Add Platform");
            Console.WriteLine("6.Show Platforms");
            Console.WriteLine("7.Update Platform Price");
            Console.WriteLine("8.Delete Platform");

            Console.WriteLine("9.Add Game");
            Console.WriteLine("10.Show Games");
            Console.WriteLine("11.Delete Game");

            Console.WriteLine("0.Exit");
            Console.Write("Choose: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Username: ");
                    var username = Console.ReadLine();
                    Console.Write("Email: ");
                    var email = Console.ReadLine();
                    Console.Write("Phone: ");
                    var phone = Console.ReadLine();
                    userService.AddUser(new User
                    {
                        Username = username,
                        Email = email,
                        Phone = phone
                    });
                    break;

                case "2":
                    userService.GetUsers();
                    break;

                case "3":
                    Console.Write("User ID: ");
                    int uid = int.Parse(Console.ReadLine());
                    Console.Write("New phone: ");
                    string? newPhone = Console.ReadLine();
                    Console.WriteLine(userService.UpdateUser(uid, newPhone));
                    break;

                case "4":
                    Console.Write("User ID: ");
                    int duid = int.Parse(Console.ReadLine());
                    Console.WriteLine(userService.DeleteUser(duid));
                    break;

                case "5":
                    Console.Write("Platform name: ");
                    var pname = Console.ReadLine();
                    Console.Write("Price: ");
                    int price = int.Parse(Console.ReadLine());
                    platformService.AddPlatform(new Platform
                    {
                        Name = pname,
                        Price = price
                    });
                    break;

                case "6":
                    platformService.GetPlatform(null);
                    break;

                case "7":
                    Console.Write("Platform ID: ");
                    int pid = int.Parse(Console.ReadLine());
                    Console.Write("New price: ");
                    int newPrice = int.Parse(Console.ReadLine());
                    Console.WriteLine(platformService.UpdatePlatform(pid, newPrice));
                    break;

                case "8":
                    Console.Write("Platform ID: ");
                    int dpid = int.Parse(Console.ReadLine());
                    Console.WriteLine(platformService.DeletePlatform(dpid));
                    break;

                case "9":
                    Console.Write("Game name: ");
                    var gname = Console.ReadLine();
                    Console.Write("Genre: ");
                    var genre = Console.ReadLine();
                    gameService.AddGame(new Game
                    {
                        name = gname,
                        genre = genre,
                        release_date = DateTime.Now
                    });
                    break;

                case "10":
                    gameService.GetGames();
                    break;

                case "11":
                    Console.Write("Game ID: ");
                    int gid = int.Parse(Console.ReadLine());
                    Console.WriteLine(gameService.DeleteGame(gid));
                    break;

                case "0":
                    return;
            }
        }
    }
}
