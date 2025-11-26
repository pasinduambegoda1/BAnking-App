public class Account
{
    public string _accountName { get; }
    public double _balance { get; private set; }

    public Account(string name, double balance)
    {
        _accountName = name;
        _balance = balance;
    }

    

    public bool Deposit( double amountAdd){
        if (amountAdd>0){
            _balance += amountAdd;
        return true;}
        else{return false;}
    }


    public bool Withdraw( double ammountOut){
        if (ammountOut<=_balance){
            _balance -= ammountOut;
            return true;
        }
        else{
            return false;
        }
    }
    

    public abstract class Transaction
    {
        protected Account Account { get; }
        protected double Amount { get; }

        protected Transaction(Account account, double amount)
        {
            Account = account;
            Amount = amount;
        }

        public abstract void Execute();
        public abstract void Print();
    }

    public class DepositTransaction : Transaction{
        public DepositTransaction(Account account, double amount) : base(account, amount) { }

        public override void Execute()
        {
            Account.Deposit(Amount);
        }

        public override void Print()
        {
            Console.WriteLine($"Deposited {Amount} into account {Account._accountName}. New balance: {Account._balance}");
        }
    }

    public class WithdrawTransaction : Transaction
    {
        public WithdrawTransaction(Account account, double amount) : base(account, amount) { }

        public override void Execute()
        {
            Account.Withdraw(Amount);
        }

        public override void Print()
        {
            Console.WriteLine($"Withdrawn {Amount} from account {Account._accountName}. New balance: {Account._balance}");
        }
    }

    public class TransferTransaction : Transaction
    {   public Account ToAccount { get; }
        public TransferTransaction(Account fromaccount, Account toaccount, double amount) : base(fromaccount, amount) {
            ToAccount = toaccount;
         }

        public override void Execute()
        {
            Account.Withdraw(Amount);
            ToAccount.Deposit(Amount);
        }

        public override void Print()
        {
            Console.WriteLine($"Transfer {Amount} into account {ToAccount._accountName} from {Account._accountName}. \n New balance:{Account._accountName} is {Account._balance} and {ToAccount._accountName} is {ToAccount._balance}  ");
        }
    }

    

}
