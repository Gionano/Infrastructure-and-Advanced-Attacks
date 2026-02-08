using System;
using System.Threading.Tasks;
using Infrastructure_and_Advanced_Attacks;

namespace Infrastructure_and_Advanced_Attacks
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Infrastructure & Advanced Attacks Toolkit");
            Console.WriteLine("1. Active Directory Enumeration Tool");
            Console.WriteLine("2. Custom Ransomware Simulator");
            Console.WriteLine("3. C2 Agent (Simulation)");
            Console.Write("Select an option: ");

            var input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    if (OperatingSystem.IsWindows())
                    {
                        ADEnumerator.Run();
                    }
                    else
                    {
                        Console.WriteLine("[!] Active Directory Enumeration is only supported on Windows.");
                    }
                    break;
                case "2":
                    RansomwareSimulator.Run();
                    break;
                case "3":
                    await C2Agent.Run();
                    break;
                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }
}
