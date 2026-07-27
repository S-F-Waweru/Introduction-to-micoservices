using CommandsService.Models;
using CommandsService.SyncDataServce.Grpc;

namespace CommandsService.Data
{
    public static class PrepDb
    {
public static void PrepPopulation(IApplicationBuilder applicationBuilder)
{
    using (var serviceScope = applicationBuilder.ApplicationServices.CreateScope())
    {
        var grpcClient = serviceScope.ServiceProvider.GetService<IPlatformsDataClient>();
        var platforms = grpcClient?.RetrunAllPlatforms();

        var repo = serviceScope.ServiceProvider.GetService<ICommandRepo>();

        if (platforms != null)
        {
            SeedData(repo!, platforms);
        }
        else
        {
            Console.WriteLine("--> Could not seed platforms, gRPC call returned null.");
        }
    }
}
    public static void SeedData(ICommandRepo repo, IEnumerable<Platform> platforms)
        {
            Console.WriteLine("Seeding new platforms.....");

            foreach (var plat in platforms)
            {
                if (!repo.ExternalPlatformExists(plat.ExternalID))
                {
                    repo.CreatePlatform(plat);
                }

                repo.SaveChanges(); 
            }
        }
    }
}