namespace AsyncAwaitTasks
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Main Program started running");
            await SayHelloAsync();
            Console.WriteLine("Main Program continues");
            Console.WriteLine("Main Method finishes running.");

        }
        static async Task SayHelloAsync()
        {
            Console.WriteLine("SayHelloAsync Method started running...");
            await Task.Delay(2000); 
            Console.WriteLine("======Hello!======");
            Console.WriteLine("SayHelloAsync Method finishes running");
        }
    }
}
