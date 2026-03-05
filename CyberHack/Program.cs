using System;

namespace CyberHack
{
    public class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("Hello LP!");
        }
        
        enum HackTool
        {
            BruteForce,
            Phishing,
            Backdoor,
            ZeroDay,
            AIOverride,
            QuantumExploit,
        }

        enum SystemType
        {
            CorporateServer,
            BankDatabase,
            SmartCityCore,
            MilitaryAI,
        }
    }
}
