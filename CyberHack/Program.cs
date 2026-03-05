using System;

namespace CyberHack
{
    public class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("Choose the System to Attack: \n" +
            "CorporateServer = 0\nBankDatabase = 1\nSmartCityCore = 2\nMilitaryAI = 3");
            Enum.TryParse(Console.ReadLine(), out SystemType system);
            

            Console.WriteLine("Choose the tools to use on the Attack:\n" + 
            "BruteForce = 0\nPhishing = 1\nBackDoor = 2\nZeroDay = 3\nAIOverride = 4\nQuantumExploit = 5");
            Enum.TryParse(Console.ReadLine(), out HackTool tool);

            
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
