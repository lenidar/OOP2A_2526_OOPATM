using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP2A_2526_OOPATM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name = "";
            float balance = 0.0f;

            FileManager.AccountCheck();

            //Console.WriteLine("What is the name of the account?");
            //name = Console.ReadLine();

            //while(true)
            //{
            //    Console.WriteLine("How much would be the initial balance of the account?");
            //    if (float.TryParse(Console.ReadLine(), out balance))
            //        break;
            //}

            //AccountInformation ai1 = new AccountInformation();
            //ai1.CreateAccount(name, balance);

            //Console.WriteLine($"Account number {ai1.GetAccID()} created");
            //Console.WriteLine($"Account name {ai1.GetName()}");
            //Console.WriteLine($"Initial Balance of {ai1.GetBalance()}");

            //List<string> accounts = new List<string>();
            //accounts.Add(ai1.GetFlatFile());

            //FileManager.FileWrite(accounts);

            List<AccountInformation> accounts = new List<AccountInformation>();
            List<string> RawRead = FileManager.FileRead();

            foreach (string raw in RawRead)
                accounts.Add(new AccountInformation());

            for (int x = 0; x < RawRead.Count; x++)
            {
                accounts[x].ReadAccount(RawRead[x]);
                Console.WriteLine($"Account number {accounts[x].GetAccID()}");
                Console.WriteLine($"Account name {accounts[x].GetName()}");
                Console.WriteLine($"Initial Balance of {accounts[x].GetBalance()}");
            }

            string accID = "";
            AccountInformation heldAccount = new AccountInformation();
            float newBalance = 0.0f;

            Console.WriteLine("Whose balance would you like to change?");
            accID = Console.ReadLine();

            for (int x = 0; x < accounts.Count; x++)
                if (accounts[x].GetAccID().Equals(accID))
                {
                    heldAccount = accounts[x];
                    break;
                }

            Console.WriteLine("What is the new balance?");
            newBalance = float.Parse(Console.ReadLine());
            heldAccount.ChangeBalance(newBalance);



            for (int x = 0; x < accounts.Count; x++)
                if (accounts[x].GetAccID().Equals(heldAccount.GetAccID()))
                {
                    accounts[x] = heldAccount;
                    break;
                }



            List<string> ffaccounts = new List<string>();
            foreach (AccountInformation account in accounts)
            {
                ffaccounts.Add(account.GetFlatFile());
            }

            FileManager.FileWrite(ffaccounts);
        }
    }
}
