using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School2
{
    internal class DataOperations
    {
        SqlConnection _con = new SqlConnection("TrustServerCertificate=True;" + //обход ошибки доверия
                    "Integrated Security=True;" +  //без логина/пароля
                    "Persist Security Info=False;" + //Не возвращать пароль после открытия (безопаснее)
                    "Initial Catalog=Student_Bebe;  " +
                    "Data Source=KLABSQLW19S1,49172");
        SqlDataAdapter _adapter; //Объявляет поле для адаптера данных

        DataTable _dt; //Объявляет поле для таблицы с данными

        private void GeneratsCommands(string SelectCommand) //центральный метод
        {
            _adapter = new SqlDataAdapter(SelectCommand, _con); //Создаёт адаптер с SELECT-командой
            if (_con.State != ConnectionState.Open)
                _con.Open();
            SqlCommandBuilder _cmdBuilder = new SqlCommandBuilder(_adapter); //'автогенератор' команд
            _adapter.DeleteCommand = _cmdBuilder.GetDeleteCommand(true);
            _adapter.InsertCommand = _cmdBuilder.GetInsertCommand(true);
            _adapter.UpdateCommand = _cmdBuilder.GetUpdateCommand(true);
        }
        public DataTable GetData(string SelectCommand)
        {
            GeneratsCommands(SelectCommand); //настраиваем адаптер
            _dt = new DataTable(); // новая пустая таблица
            _adapter.Fill(_dt); // выполняем SELECT и наполняем
            return _dt;

        }
        public int SaveAll()
        {
            var Rows = _adapter.Update(_dt); //сохранение всех изменений из DataTable обратно в базу данных и получение количества реально изменённых строк
            return Rows;
        }
    }
}
