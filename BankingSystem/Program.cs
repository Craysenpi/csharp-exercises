using System;

namespace BankingSystem
{
    class Program
    {
        public static void Main(string[] args)
        {
            int balance = 5000;

            int amount;

            Console.Write("Your SAVING ACCOUNT Balance: "+balance);
            
            Console.Write("\n\nEnter your Withdrawal amount: ");
            try
            {
                amount = int.Parse(Console.ReadLine());
                if (amount <= 5000)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Withdrawal successful! Your new balance: Php " + (balance - amount));
                    return;

                }

                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Withdrawal Failed: Account Balance NOT SUFFICIENT. ");
                    return;

                }


            }
            
            catch (FormatException ex)
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("Invalid input. Please Input a VALID NUMERID amount.");
                return;

            }
            finally
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("---End of the Transaction---");
                
            }


            









        }

    }
}
