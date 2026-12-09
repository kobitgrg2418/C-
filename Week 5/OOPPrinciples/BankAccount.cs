namespace OOPPrinciples
{
    public class BankAccount
    {
        // TODO 1: private fields
        private string accountNumber;
        private double balance;
        // TODO 2: constructor taking accountNumber and opening balance (validate balance)
        public BankAccount(string accountNumber, double openingBalance)
        {
            this.accountNumber = accountNumber;
            if (openingBalance < 0)
            {
                throw new ArgumentException("Opening balance cannot be negative.");
            }
            this.balance = openingBalance;
        }
        // TODO 3: public string AccountNumber { get; }
        public string AccountNumber
        {
            get { return accountNumber; }
        }
        // TODO 4: public double Balance { get; private set; } with validation in set
        public double Balance
        {
            get { return balance; }
            private set
            {
                if (value <= 0)
                {
                    Console.WriteLine("Rejected: Balance cannot be negative or zero.");
                }
                else
                {
                    this.balance = value;
                }
                
            }
        }
        // TODO 5: Deposit(double amount) and Withdraw(double amount) with checks
        public void Deposit(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Deposit rejected: amount must be positive.");
                return;
            }
            else
            {
                balance =  balance + amount;
                Console.WriteLine($"Deposited {amount:C}. New balance: {Balance:C}");
            }
        }
        public void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdrawal rejected: amount must be positive.");
                return;
            }
            if (amount > balance)
            {
                Console.WriteLine("Withdrawal rejected: insufficient funds.");
                return;
            }
            else
            {
                balance = balance - amount;
                Console.WriteLine($"Withdrew {amount:C}. New balance: {Balance:C}");
            }   
        }
    }
}