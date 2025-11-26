namespace CustomExceptions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                BankAccount account = new BankAccount("123456", 1000);
                Console.WriteLine($"Voy a comprar flores amarillas: {account.Withdraw(500)}");
                Console.WriteLine($"Voy a llevarla al cine: {account.Withdraw(800)}");


            }
            catch (InsuficientBalanceException ex)
            {
                Console.WriteLine($"Custom Exception Caugh: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Argument Exception Caugh: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"General Exception Caugh {ex.Message}");
            }
            finally {
                Console.WriteLine("Gracias por usar los servicios del banco");
            }
        }
    }

    public class InsuficientBalanceException: Exception
    {
        public InsuficientBalanceException(): base("Saldo insuficiente para esta operacion"){}
        public InsuficientBalanceException(string message) : base(message) { }
        public InsuficientBalanceException(string message, Exception inner): base(message, inner) { }
    }

    public class BankAccount
    {
        public string AccountNumber { get; set; }
        public decimal Balance { get; private set; }
        public BankAccount(string accountNumber, decimal initialBalance)
        {
            AccountNumber = accountNumber;
            Balance = initialBalance;
        }
        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("El monto debe ser positivo");
            }
            Balance = amount;
        }
        public string Withdraw(decimal amount)
        {
            var originalBalance = Balance;
            if (amount <= 0)
            {
                throw new ArgumentException("El retiro debe ser positivo");
            }
            if (amount > Balance)
            {
                throw new InsuficientBalanceException($"No es posible retirar {amount} de la cuenta {AccountNumber} con saldo de {Balance}");
            }

            Balance -= amount;
            
            return $"Ha retirado {amount} de la cuenta {AccountNumber}. Saldo original: {originalBalance}, Nuevo saldo: {Balance}";
        }
    }

}
