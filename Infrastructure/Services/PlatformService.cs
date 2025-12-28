using Dapper;
using Domain;
using Npgsql;

public class PlatformService : ApplicationDB_Context
{
    public void AddPlatform(Platform platform)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = "insert into platforms(name, price) values(@name, @price)";
        conn.Execute(query, new
        {
           platform.Name,
           platform.Price
        });
    }

    public void GetPlatform(Platform platform)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var platfomrs = conn.Query<Platform>("select * from platforms");
       foreach(var platfomr in platfomrs)
        {
            System.Console.WriteLine($"{platfomr.Id}--{platfomr.Name}--{platfomr.Price}");
        }
    }

    public string UpdatePlatform(int PlatformId, int newPrice)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = "update platforms set price = @price where id = @id";
        var res = conn.Execute(query, new{id = PlatformId, price = newPrice});
        return res == 0 ? "can't update platform" : "Platform update successfully";
    }

    public string DeletePlatform(int PlatformId)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = "delete from platforms where id = @id";
        var res = conn.Execute(query, new
        {
            id = PlatformId
        });
       
        return res == 0 ? "Can't delete platfomr" : "Platfrom update successfully";
    }
}
