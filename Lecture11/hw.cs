using System;
using System.Collections.Generic;

class InsufficientBalanceException : Exception
{
    public InsufficientBalanceException(string message) : base(message) { }
}

class Account
{
    public string Owner { get; private set; }
    public decimal Balance { get; private set; }
    public DateTime OpenedOn { get; private set; }

    private List<string> transactions = new List<string>();

    public Account(string owner, DateTime openedOn)
    {
        Owner = owner;
        OpenedOn = openedOn;
    }
    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        Balance += amount;
        transactions.Add($"{DateTime.Now:dd.MM.yyyy HH:mm} | Yatırma | {amount}");
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount));
        if (amount > Balance)
            throw new InsufficientBalanceException($"Yetersiz bakiye: {Balance}");

        Balance -= amount;
        transactions.Add($"{DateTime.Now:dd.MM.yyyy HH:mm} | Çekme | {amount}");
    }

    public void PrintStatement()
    {
        TimeSpan openTime = DateTime.Now - OpenedOn;  
        Console.WriteLine($"Sahibi: {Owner}, Bakiye: {Balance}");
        Console.WriteLine($"Hesap {openTime.Days} gündür açık.");

        foreach (string t in transactions)
            Console.WriteLine(t);
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Adiniz: ");
        Account account = new Account(Console.ReadLine() ?? "", DateTime.Now.AddDays(-30));

        while (true)
        {
            Console.Write("\n1-Yatır  2-Çek  3-Özet  0-Çıkış : ");
            string choice = Console.ReadLine() ?? "0";

            if (choice == "0")
                break;
            else if (choice == "1" || choice == "2")
                MakeTransaction(account, choice);
            else if (choice == "3")
                account.PrintStatement();
            else
                Console.WriteLine("Gecersiz secim.");
        }
    }

    static void MakeTransaction(Account account, string choice)
    {
        try
        {
            Console.Write("Miktar: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                Console.WriteLine("Gecerli bir sayi girin.");
                return;  
            }

            if (choice == "1")
                account.Deposit(amount);
            else
                account.Withdraw(amount);

            Console.WriteLine($"Yeni bakiye: {account.Balance}");
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine("Miktar 0'dan büyük olmali.");
        }
        catch (InsufficientBalanceException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (OverflowException)
        {
            Console.WriteLine("Sayi çok büyük.");
        }
        finally
        {
            Console.WriteLine("Transaction finished");
        }
    }
}