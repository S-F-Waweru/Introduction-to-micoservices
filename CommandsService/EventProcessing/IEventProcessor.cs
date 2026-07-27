namespace CommandsService.Eventprocessor
{
    public interface IEventProcessor
    {
        void ProcessEvent (string message);
    }
}