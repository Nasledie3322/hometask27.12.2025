using Domain;

public interface IGameService
{
    void AddGame(Game game);
    void GetGames();
    string DeleteGame(int id);
    
}

