using System;

public class Program
{
    private static Bank _bank = new Bank(); // Create a Bank object

    public static void Main(string[] args)
    {
        while (true)
        {
            // Display menu options
            Console.WriteLine("1. Add New Account");
            Console.WriteLine("2. Deposit Money");
            Console.WriteLine("3. Withdraw Money");
            Console.WriteLine("4. Transfer Money");
            Console.WriteLine("5. Exit");

            // Get user choice
            Console.Write("Enter your choice: ");
            int choice = Convert.ToInt32(Console.ReadLine());

            // Perform action based on user choice
            switch (choice)
            {
                case 1:
                    AddNewAccount();
                    break;
                case 2:
                    DepositMoney();
                    break;
                case 3:
                    WithdrawMoney();
                    break;
                case 4:
                    TransferMoney();
                    break;
                case 5:
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }

    private static void AddNewAccount()
    {
        Console.Write("Enter account name: ");
        string? name = Console.ReadLine();
        Console.Write("Enter starting balance: ");
        double balance = Convert.ToDouble(Console.ReadLine());

        // Create a new account object
        Account account = new Account(name, balance);

        // Add the account to the bank
        _bank.AddAccount(account);
    }

    private static void DepositMoney()
    {
        Console.Write("Enter account name: ");
        string? name = Console.ReadLine();
        Account account = _bank.GetAccount(name);

        if (account == null)
        {
            Console.WriteLine("Account not found.");
            return;
        }

        Console.Write("Enter amount to deposit: ");
        double amount = Convert.ToDouble(Console.ReadLine());

        // Create a new deposit transaction
        //Account account = new Account();
        Account.DepositTransaction transaction = new Account.DepositTransaction(account, amount);
        //DepositTransaction transaction = new DepositTransaction(account, amount);

        // Execute the transaction
        _bank.ExecuteTransaction(transaction);

        // Print transaction details
        transaction.Print();
    }

    private static void WithdrawMoney()
    {
        Console.Write("Enter account name: ");
        string? name = Console.ReadLine();
        Account account = _bank.GetAccount(name);

        if (account == null)
        {
            Console.WriteLine("Account not found.");
            return;
        }

        Console.Write("Enter amount to withdraw: ");
        double amount = Convert.ToDouble(Console.ReadLine());

        // Create a new deposit transaction
        //Account account = new Account();
        Account.WithdrawTransaction transaction = new Account.WithdrawTransaction(account, amount);
        //DepositTransaction transaction = new DepositTransaction(account, amount);

        // Execute the transaction
        _bank.ExecuteTransaction(transaction);

        // Print transaction details
        transaction.Print();
    }

    private static void TransferMoney()
    {
       Console.Write("Enter Sender account name: ");
        string? name = Console.ReadLine();
        Account? fromaccount = _bank.GetAccount(name);

        if (fromaccount == null)
        {
            Console.WriteLine("Account not found.");
            return;
        }

        Console.Write("Enter Receiver account name: ");
        string? name2 = Console.ReadLine();
        Account toaccount = _bank.GetAccount(name2);

        if (toaccount == null)
        {
            Console.WriteLine("Account not found.");
            return;
        }

        Console.Write("Enter amount to deposit: ");
        double amount = Convert.ToDouble(Console.ReadLine());

        // Create a new deposit transaction
        //Account account = new Account();
        Account.TransferTransaction transaction = new Account.TransferTransaction(fromaccount,toaccount, amount);
        //DepositTransaction transaction = new DepositTransaction(account, amount);

        // Execute the transaction
        _bank.ExecuteTransaction(transaction);

        // Print transaction details
        transaction.Print();
    }
}
