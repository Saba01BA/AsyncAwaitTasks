namespace AsyncAwaitTasks
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            /* Task 1 
            Console.WriteLine("Main Program started running");
            await SayHelloAsync();
            Console.WriteLine("Main Program continues");
            Console.WriteLine("Main Method finishes running.");
*/

            /* Task 2 */

            Console.WriteLine("Main Program is running");
            Console.WriteLine("Wait a sec...");
            Console.WriteLine(await GetNumberAsync());
            


        }
        static async Task SayHelloAsync()
        {
            Console.WriteLine("SayHelloAsync Method started running...");
            await Task.Delay(2000); 
            Console.WriteLine("======Hello!======");
            Console.WriteLine("SayHelloAsync Method finishes running");
        }

        static async Task<int> GetNumberAsync()
        {
            await Task.Delay(1000);
            int num = 42;
            return num;
        }
    }
}
