using System.Diagnostics;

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

            /* Task 2 

            Console.WriteLine("Main Program is running");
            Console.WriteLine("Wait a sec...");
            Console.WriteLine(await GetNumberAsync());
            */

            /* Task 3
            var stopwatch = Stopwatch.StartNew();
            await DownloadData(1);
            await DownloadData(2);
            stopwatch.Stop();
            Console.WriteLine($"\nExecution time WITHOUT =Task.WhenAll= needed: {stopwatch.ElapsedMilliseconds} ms");
            Console.WriteLine("\n\n\n");
            var stopwatch1 = Stopwatch.StartNew();
            await Task.WhenAll(DownloadData(3), DownloadData(4));
            stopwatch1.Stop();
            Console.WriteLine($"\nExecution time WITH =Task.WhenAll= needed: {stopwatch1.ElapsedMilliseconds} ms");
            */

           

            int[] ids = new int[] { -1, 2, 3 };
            var tasks = new List<Task>();
            foreach (var id in ids)
            {
                try
                {
                    string user = await FetchUserFromDbAsync(id);
                    Console.WriteLine(user);
                }
                catch (ArgumentException x)
                {
                    Console.WriteLine($"User {id}, not Found: {x.Message}");
                }
            }

            //========================================================================
            // TODO: try SafeFetchUserAsync wrapper for concurrent + resilient version
            //========================================================================




        }

        static async Task<string?> FetchUserFromDbAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException();
            }
           
                string user = $"User {id}";
            await Task.Delay(1500);
                return user;
           
        }


        static async Task DownloadData(int order) //3
        {
            Console.WriteLine($"Started Downloading Data{order}");
            await Task.Delay(1000);
            Console.WriteLine($"Finished Downloading Data{order}");

        }


        static async Task<int> GetNumberAsync() //2
        {
            await Task.Delay(1000);
            int num = 42;
            return num;
        }
        static async Task SayHelloAsync()//1
        {
            Console.WriteLine("SayHelloAsync Method started running...");
            await Task.Delay(2000); 
            Console.WriteLine("======Hello!======");
            Console.WriteLine("SayHelloAsync Method finishes running");
        }

       
    }
}
