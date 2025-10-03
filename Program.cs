namespace BankAccount
{
    public class BankAccount
    {
        public decimal Balance { get; private set; }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Deposit amount must be positive.", nameof(amount));
            Balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Withdrawal amount must be positive.", nameof(amount));
            if (amount > Balance)
                throw new InvalidOperationException("Insufficient funds.");
            Balance -= amount;
        }
    }

    internal class Program
    {
        
        static void Main()
            {
              BankAccount account = new BankAccount("tarun", 1000000);
              account.Withdraw(11000);
              account.Deposit(61000);
              account.DisplayBalance();
            }
        }
    }

