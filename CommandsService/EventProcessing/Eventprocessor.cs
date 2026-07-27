using System.Diagnostics.Eventing.Reader;
using System.Text.Json;
using AutoMapper;
using CommandsService.Data;
using CommandsService.Dtos;
using CommandsService.Models;

namespace CommandsService.Eventprocessor
{
    public class EventProcessor : IEventProcessor
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IMapper _mapper;

        public EventProcessor(
            IServiceScopeFactory scopeFactory, 
            AutoMapper.IMapper mapper
        )
        {
            _scopeFactory = scopeFactory;
            _mapper = mapper;
        }

        public void ProcessEvent(string message)
        {
            var eventType = DetermineEvent(message);

            switch(eventType){
                case EventType.PlatformPublished:
                    AddPlatform(message);
                    break;
                default:
                    break;
            }
        }


 private void AddPlatform(string platformPublishedMessage)
        {
            using(var scope = _scopeFactory.CreateScope())
            {
                var repo = scope.ServiceProvider.GetRequiredService<ICommandRepo>();

                var platformPublishedDto = JsonSerializer.Deserialize<PlatformPublishedDto>(platformPublishedMessage);

                try
                {
                    
                    var plat = _mapper.Map<Platform>(platformPublishedDto);
                    if(!repo.ExternalPlatformExists(plat.ExternalID  ))
                    {
                        repo.CreatePlatform(plat);
                        repo.SaveChanges();
                                                Console.WriteLine("==>Platform addede.....");

                    }else
                    {
                        Console.WriteLine("==>Platform already exists.....");
                    }
                }
                catch(Exception ex)
                {
                    Console.WriteLine($" --> Could not add Platform to DB {ex.Message}");
                }
                 
            }
        }


// User to uderstand what the event we are getting
        private EventType DetermineEvent(string notificationMessage)
        {
            Console.WriteLine("--> Determining Event");
            var eventType = JsonSerializer.Deserialize<GenericEventDto>(notificationMessage)!;

            switch(eventType.Event)
            {
                case "Platform_Published":
                    Console.WriteLine("--> Platform Publshed Event detected");
                    return EventType.PlatformPublished;
                default:
                    Console.WriteLine("==> could not determine the event type");
                    return EventType.Undetermined;

            }
        }
    }



    // / enum
    enum EventType
    {
        PlatformPublished,
        Undetermined
    }
}