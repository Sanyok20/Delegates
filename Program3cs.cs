namespace Delegates3
{
    class CreditCard
    {
        public string CardNumber;
        public string Owner;
        public string ExpirationDate;
        public string Pin;
        public double CreditLimit;
        public double Balance;

        public event Action<double> AddMoney;
        public event Action<double> SpendMoney;
        public event Action UseCreditMoney;
        public event Action<double> TargetAmountReached;
        public event Action ChangePin;

        public CreditCard(string number, string owner, string date, string pin, double limit, double balance)
        {
            CardNumber = number;
            Owner = owner;
            ExpirationDate = date;
            Pin = pin;
            CreditLimit = limit;
            Balance = balance;
        }

        public void Deposit(double amount)
        {
            Balance += amount;
            AddMoney?.Invoke(amount);
        }

        public void Spend(double amount)
        {
            if (Balance >= amount)
            {
                Balance -= amount;
            }
            else if (Balance + CreditLimit >= amount)
            {
                Balance -= amount;
                UseCreditMoney?.Invoke();
            }
            else
            {
                Console.WriteLine("Not enough money");
                return;
            }

            SpendMoney?.Invoke(amount);

            if (Balance >= 10000)
            {
                TargetAmountReached?.Invoke(Balance);
            }
        }

        public void SetPin(string newPin)
        {
            Pin = newPin;
            ChangePin?.Invoke();
        }
    }

    internal class Program3
    {
        static void Main(string[] args)
        {
            CreditCard card = new CreditCard("278625498634", "Artem Mykytyshyn", "12/29", "1234", 5000, 3000);

            card.AddMoney += amount => Console.WriteLine($"Account replenished: +{amount}");

            card.SpendMoney += amount => Console.WriteLine($"Money spent: -{amount}");

            card.UseCreditMoney += () => Console.WriteLine("Credit funds are being used");

            card.TargetAmountReached += balance => Console.WriteLine($"Target amount reached. Balance = {balance}");

            card.ChangePin += () => Console.WriteLine("PIN changed");

            card.Deposit(8000);
            card.Spend(4000);
            card.SetPin("5555");
        }
    }
}