using CommandsService.Models;

namespace CommandsService.Data;

public interface ICommandRepo
{
    bool SaveChanges();
    
    // platform
    IEnumerable<Platform> GetAllPlatforms();
    void CreatePlatform(Platform plat);
    bool PlatExists(int platformId);

    bool ExternalPlatformExists(int ExternalPlatformId);
    
    
    // Commands
    IEnumerable<Command> GetCommandsForPlatformId(int platformId);
    Command? GetCommand(int platformId, int commandId);
    void CreateCommand(int platformId, Command command);
}