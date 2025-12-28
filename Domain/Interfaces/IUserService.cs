using Domain;

public interface IUserService
{
    void AddUser(User user);
    void GetUsers();
    string UpdateUser(int UserId, string newPhone);
    string DeleteUser(int id);
}