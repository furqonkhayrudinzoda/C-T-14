namespace C_T_14;
class BankAccount
{
    public string AccountNumber { get; set; }
    public decimal Balance { get; set; }
    public string Owner { get; set; }
    public BankAccount(string accountNumber, decimal balance, string owner)
    {
        AccountNumber = accountNumber;
        Balance = balance;
        Owner = owner;
    }
    public void TopUp(decimal amount)
    {
        Balance += amount;
        Console.WriteLine($"Added: {amount}");
    }
    public void Withdraw(decimal amount)
    {
        if (amount <= Balance)
        {
            Balance -= amount;
            Console.WriteLine($"Withdrawn: {amount}");
        }
        else
        {
            Console.WriteLine("Not enough balance!");
        }
    }
    public void PrintStatement()
    {
        Console.WriteLine($"Owner: {Owner}");
        Console.WriteLine($"Account Number: {AccountNumber}");
        Console.WriteLine($"Balance: {Balance}");
    }
}
