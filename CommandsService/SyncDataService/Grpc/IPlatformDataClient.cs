using CommandsService.Models;

namespace  CommandsService.SyncDataServce.Grpc
{
    public interface IPlatformsDataClient
    {
        IEnumerable<Platform> RetrunAllPlatforms();
    }
}