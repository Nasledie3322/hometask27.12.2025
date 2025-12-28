using Dapper;
using Domain;
using Npgsql;

public class UserService : ApplicationDB_Context
{
    public void AddUser(User user)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = @"insert into users(username, email, phone)
                      values (@username, @email, @phone)";
        conn.Execute(query,new{user.Username, user.Email, user.Phone});
    }

    public void GetUsers()
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var users = conn.Query<User>("select * from users");
        foreach(var user in users)
        {
            System.Console.WriteLine($"{user.Id}--{user.Username}--{user.Email}--{user.Phone}");
        }
    }

    public string UpdateUser(int UserId, string newPhone)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = @"update users 
                      set phone = @phone 
                      where id = @id";

       var res = conn.Execute(query, new{id = UserId, phone = newPhone});

        return res == 0 ? "User not found" : "User updated successfully";
    }

    public string DeleteUser(int userid)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = "delete from users where id = @id";
        var res = conn.Execute(query, new{id = userid});

        return res == 0 ? "User not found" : "User deleted successfully";
    }
}
