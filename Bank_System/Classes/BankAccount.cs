using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_System.Classes
{
    //Статусы банковского счета
    public enum Status { Открыт, Закрыт, Заблокирован };

    /// <summary>
    /// Внешний класс Банковский счет (текущий)
    /// </summary>
    public class BankAccount
    {
        //Скрытые поля класса
        private int idAccount;                  //номер счета
        private DateTime dateOpenAccount;      //дата открытия счета
        private Client sender;                //данные клиента - сложный тип
        private decimal amountOnAccount;     //сумма на счету
        private Status status;              //статус счета - значения из перечисления

        /// <summary>
        /// Свойства для полей
        /// </summary>
        public int IdAccount { get { return idAccount; } } //только для чтения
        public DateTime DateOpenAccount { get { return dateOpenAccount; } } //только для чтения
        public Client Sender { get { return sender; } set { sender = value; } }
        public decimal AmountOnAccount
        {
            get { return amountOnAccount; }
            set
            {
                if (amountOnAccount < 0) throw new ArgumentException("Баланс не может быть отрицательным");
                amountOnAccount = value;
            }
        }
        public Status Status
        {
            get { return status; }
            set
            {
                if (status == Status.Закрыт && value != Status.Закрыт) throw new InvalidOperationException("Нельзя изменить статус закрытого счета");
                status = value;
            }
        }

        /// <summary>
        /// расчетное свойство - активен ли счет
        /// </summary>
        public bool IsActive => status == Status.Открыт;

        /// <summary>
        /// расчетное свойство - заблокирован ли счет
        /// </summary>
        public bool IsBlocked => status == Status.Заблокирован;

        /// <summary>
        /// Конструктор по умолчанию - нейтральные значения
        /// </summary>
        public BankAccount()
        {
            idAccount = 0;
            dateOpenAccount = DateTime.Now;
            sender = new Client();
            amountOnAccount = 0;
            status = Status.Открыт;
        }

        /// <summary>
        /// Конструктор с параметрами (только необходимые значения)
        /// </summary>
        /// <param name="idAccount"></param>
        /// <param name="sender"></param>
        public BankAccount(int idAccount, Client sender)
        {
            if (idAccount <= 0) throw new ArgumentException("Номер счета должен быть положительным");
            this.idAccount = idAccount;
            dateOpenAccount = DateTime.Now;
            this.sender = sender;
            amountOnAccount = 0;
            status = Status.Открыт;
        }

        /// <summary>
        /// Конструктор с параметрами - задает всем полям конкретные значения
        /// </summary>
        /// <param name="idAccount"></param>
        /// <param name="dateOpenAccount"></param>
        /// <param name="sender"></param>
        /// <param name="amountOnAccount"></param>
        /// <param name="status"></param>
        public BankAccount(int idAccount, DateTime dateOpenAccount, Client sender, int amountOnAccount, Status status)
        {
            if (idAccount <= 0) throw new ArgumentException("Номер счета должен быть положительным");
            this.idAccount = idAccount;
            this.dateOpenAccount = dateOpenAccount;
            this.sender = sender;
            if (amountOnAccount < 0) throw new ArgumentException("Баланс не может быть отрицательным");
            this.amountOnAccount = amountOnAccount;
            this.status = status;
        }

        /// <summary>
        /// Внутренний метод смены статуса у счета
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        private void ChangeStatus(Status newStatus)
        {
            status = newStatus;
        }

        /// <summary>
        /// Внутренний метод, проверяющий возможны ли действия со счетом
        /// </summary>
        /// <returns></returns>
        private bool CanOperation()
        {
            return status == Status.Открыт;
        }

        /// <summary>
        /// Открытый метод пополнения счета
        /// </summary>
        /// <param name="amount"></param>
        public void ReplenishAccount(decimal amount)
        {
            if (!CanOperation())
                throw new InvalidOperationException("Счет недоступен для операций.");
            if (amount <= 0)
                throw new ArgumentException("Сумма должна быть положительной.");
            amountOnAccount += amount;
        }

        /// <summary>
        /// Метод снятия со счета
        /// </summary>
        /// <param name="amount"></param>
        public void Withdraw(decimal amount)
        {
            if (!CanOperation())
                throw new InvalidOperationException("Счет недоступен для операций.");
            if (amount <= 0)
                throw new ArgumentException("Сумма должна быть положительной.");
            if (amountOnAccount < amount)
            {
                ChangeStatus(Status.Заблокирован);
                throw new InvalidOperationException("Недостаточно средств. Счет заблокирован.");
            }
            amountOnAccount -= amount;
        }

        /// <summary>
        ///  Метод перевод на другой счет
        /// </summary>
        /// <param name="amount">Сумма перевода</param>
        /// <param name="targetAccount">Получатель</param>
        public void TransferAnotherAccount(decimal amount, BankAccount targetAccount)
        {
            if (!CanOperation())
                throw new InvalidOperationException("Счет недоступен для операций.");
            if (amount <= 0)
                throw new ArgumentException("Сумма должна быть положительной.");
            if (amountOnAccount < amount)
            {
                ChangeStatus(Status.Заблокирован);
                throw new InvalidOperationException("Недостаточно средств. Счет заблокирован.");
            }
            amountOnAccount -= amount;
            targetAccount.ReplenishAccount(amount);
        }

        /// <summary>
        /// Метод блокировки счета
        /// </summary>
        public void Block()
        {
            ChangeStatus(Status.Заблокирован);
        }

        /// <summary>
        /// Метод разблокировки счета
        /// </summary>
        public void Unblock()
        {
            if (status == Status.Заблокирован)
                ChangeStatus(Status.Открыт);
        }

        /// <summary>
        /// Метод закрытия счета
        /// </summary>
        /// <exception cref="InvalidOperationException"></exception>
        public void CloseAccount()
        {
            if (amountOnAccount == 0)
                ChangeStatus(Status.Закрыт);
            else
                throw new InvalidOperationException("Нельзя закрыть счет с деньгами");
        }

        /// <summary>
        /// Метод вывода информации о счете
        /// </summary>
        /// <returns></returns>
        public string GetInfoAccount()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Номер счета:" + this.idAccount);
            sb.AppendLine("Дата открытия счета:" + this.dateOpenAccount);
            sb.AppendLine("Данные клиента:" + this.sender);
            sb.AppendLine("Сумма на счету:" + this.amountOnAccount);
            sb.AppendLine("Статус счета:" + this.status);
            return sb.ToString();
        }

        /// <summary>
        /// Перегрузка операции "+ для объединения 2 счетов"
        /// </summary>
        /// <param name="account1"></param>
        /// <param name="account2"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public static BankAccount operator +(BankAccount account1, BankAccount account2)
        {
            if (account1 == null || account2 == null) throw new ArgumentNullException("Счета не могут быть null");

            if (!account1.CanOperation() || !account2.CanOperation()) throw new InvalidOperationException("Один из счетов недоступен для операций");

            if (account1 == account2) throw new InvalidOperationException("Нельзя объединить счет с самим собой");

            if (account1.sender != account2.sender) throw new InvalidOperationException("Нельзя объединить счета разных владельцев");

            decimal amountToTransfer = account1.AmountOnAccount;
            account1.TransferAnotherAccount(amountToTransfer, account2);

            //account1.CloseAccount();  ??????

            return account2;
        }

        /// <summary>
        /// Перегрузка операции "==" для сравнения счетов по номерам
        /// </summary>
        /// <param name="account1"></param>
        /// <param name="account2"></param>
        /// <returns></returns>
        public static bool operator ==(BankAccount account1, BankAccount account2)
        {
            if (ReferenceEquals(account1, account2)) return true;
            if (account1 is null || account2 is null) return false;

            return account1.IdAccount == account2.IdAccount;
        }

        /// <summary>
        /// Перегрузка операции "!=" для сравнения счетов по номерам
        /// </summary>
        /// <param name="account1"></param>
        /// <param name="account2"></param>
        /// <returns></returns>
        public static bool operator !=(BankAccount account1, BankAccount account2)
        {
            return !(account1 == account2);
        }

        /// <summary>
        /// Перегрузка операции "-" для снятия средств с одного счета
        /// </summary>
        /// <param name="account"></param>
        /// <param name="amount"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static BankAccount operator -(BankAccount account, decimal amount)
        {
            if (account == null) throw new ArgumentNullException(nameof(account), "Счет не может быть null");

            account.Withdraw(amount);
            return account;
        }

        /// <summary>
        /// Перегрузка операции "+" для пополнения счета
        /// </summary>
        /// <param name="account"></param>
        /// <param name="amount"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static BankAccount operator +(BankAccount account, decimal amount)
        {
            if (account == null) throw new ArgumentNullException(nameof(account), "Счет не может быть null");
            account.ReplenishAccount(amount);
            return account;
        }

        /// <summary>
        /// Перегрузка операции "-" для перевода всех средств с 1 счета на другой
        /// </summary>
        /// <param name="sourceAccount">исходный счет</param>
        /// <param name="targetAccount">целевой, на тот который переводим</param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public static BankAccount operator -(BankAccount sourceAccount, BankAccount targetAccount)
        {
            if (sourceAccount == null || targetAccount == null)
                throw new ArgumentNullException("Счета не могут быть null");
            if (!sourceAccount.CanOperation() || !targetAccount.CanOperation())
                throw new InvalidOperationException("Один из счетов недоступен для операций");
            if (sourceAccount == targetAccount)
                throw new InvalidOperationException("Нельзя перевести средства на тот же счет");

            if (sourceAccount.sender != targetAccount.sender)
                throw new InvalidOperationException("Нельзя переводить средства между счетами разных владельцев");

            decimal amountToTransfer = sourceAccount.AmountOnAccount;
            sourceAccount.TransferAnotherAccount(amountToTransfer, targetAccount);

            return sourceAccount;
        }

        /// <summary>
        /// Переопределение метода Equals
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;

            return this == (BankAccount)obj;
        }

        /// <summary>
        /// Переопределения метода GetHashCode
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            return IdAccount.GetHashCode();
        }
    }
}
