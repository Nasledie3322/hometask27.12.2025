using Dapper;
using Domain;
using Npgsql;
using NpgsqlTypes;

public class GameService : ApplicationDB_Context
{
   public void AddGame(Game game)
{
    using var conn = new NpgsqlConnection(connString);
    conn.Open();
    var query = @"insert into games(name, genre, realese_date) values (@name, @genre, @release_date)";
    conn.Execute(query, new
    {
       game.name,
       game. genre,
       game.release_date

    });
}


    public void GetGames()
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        var games = conn.Query<Game>("select * from games");
        foreach(var game in games)
        {
            System.Console.WriteLine($"{game.id}--{game.name}--{game.genre}--{game.platform_id}");
        }
    }
   public string DeleteGame(int gameId)
{
    using var conn = new NpgsqlConnection(connString);
    conn.Open();

    var query = "delete from games where id = @id";
    var res = conn.Execute(query, new{id = gameId});
    return res == 0 ? "can not delete game" : "Game deleted successfully";
}

}
