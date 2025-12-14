using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_System.Classes
{
    /// <summary>
    /// Открытый класс клиент
    /// </summary>
    public class Client
    {
        //Скрытые поля класса
        private string fullName;          //ФИО
        private int dataPassport;         //Паспорт
        private DateTime birthDate;        //Дата рождения

        /// <summary>
        /// Конструктор по умолчанию
        /// </summary>
        public Client()
        {
            fullName = "";
            dataPassport = 0;
            birthDate = DateTime.MinValue;

        }

        /// <summary>
        /// Конструктор с параметрами
        /// </summary>
        /// <param name="fullName"></param>
        /// <param name="dataPassport"></param>
        /// <param name="birthDate"></param>
        public Client(string fullName, int dataPassport, DateTime birthDate)
        {
            this.fullName = fullName;
            if (dataPassport <= 0) throw new ArgumentException("Номер паспорта должен быть положительным");
            this.dataPassport = dataPassport;

            if (birthDate > DateTime.Now) throw new ArgumentException("Дата рождения не может быть в будущем");
            this.birthDate = birthDate;
        }

        /// <summary>
        /// Открытый метод составляет строку информации о клиенте (ФИО, паспорт, дата рождения)
        /// </summary>
        /// <returns></returns>
        public string OutDataClient()
        {
            return "ФИО" + this.fullName + "Серия, номер паспорта" + this.dataPassport + "Дата рождения" + this.birthDate;
        }
    }
}
