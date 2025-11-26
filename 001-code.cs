using System;
using System.Collections.Generic;

public class Bank
{
    // List to hold accounts
    private List<Account> _accounts;

    // Constructor to initialize the list
    public Bank()
    {
        _accounts = new List<Account>();
    }

    // Method to add an account to the bank
    public void AddAccount(Account account)
    {
        _accounts.Add(account);
    }

    // Method to get an account by name
    public Account GetAccount(string name)
    {
        foreach (var account in _accounts)
        {
            if (account._accountName == name)
            {
                return account;
            }
        }
        return null;
    }

    // Method to execute a transaction
    public void ExecuteTransaction(Account.Transaction transaction)
    {
        transaction.Execute();
    }
}
