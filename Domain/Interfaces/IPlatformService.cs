using Domain;

public interface IPlatformService
{
    void AddPlatform(Platform platform);
    void GetPlatforms();
    string UpdatePlatform(int PlatformId, int newPrice);
    string DeletePlatform(int id);
}