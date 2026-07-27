using AutoMapper;
using CommandsService.Models;
using Grpc.Net.Client;
using PlatformService;

namespace  CommandsService.SyncDataServce.Grpc
{
    public class PlatformDataClient : IPlatformsDataClient
    {
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;

        public PlatformDataClient(IConfiguration configuration, IMapper mapper)
{
    _configuration = configuration;
    _mapper = mapper;
}

        public IEnumerable<Platform> RetrunAllPlatforms()
        {
         Console.WriteLine($"==> Calling  Grpc Service  {_configuration["GrpcPlatform"] }"); 
         var  channel = GrpcChannel.ForAddress(_configuration["GrpcPlatform"]!);
         var client  = new GrpcPlatform.GrpcPlatformClient(channel);

         var request = new GetAllRequest();

         try
         {
            var reply = client.GetAllPlatforms(request);
            return _mapper.Map<IEnumerable<Platform>>(reply.Platform);
         }
         catch (Exception ex)
         {
            Console.WriteLine($" -->could not  Call the Grpcs Servver { ex.Message}");
            return null;
         }
        }
    }
}