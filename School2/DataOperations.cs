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
        SqlConnection _con = new SqlConnection("TrustServerCertificate=True;" +
                    "Integrated Security=True;" +
                    "Persist Security Info=False;" +
                    "Initial Catalog=Student_Bebe;  " +
                    "Data Source=KLABSQLW19S1,49172");
        SqlDataAdapter _adapter;

        DataTable _dt;

        private void GeneratsCommands(string SelectCommand)
        {
            _adapter = new SqlDataAdapter(SelectCommand, _con);
            if (_con.State != ConnectionState.Open)
                _con.Open();
            SqlCommandBuilder _cmdBuilder = new SqlCommandBuilder(_adapter);
            _adapter.DeleteCommand = _cmdBuilder.GetDeleteCommand(true);
            _adapter.InsertCommand = _cmdBuilder.GetInsertCommand(true);
            _adapter.UpdateCommand = _cmdBuilder.GetUpdateCommand(true);
        }
        public DataTable GetData(string SelectCommand)
        {
            GeneratsCommands(SelectCommand);
            _dt = new DataTable();
            _adapter.Fill(_dt);
            return _dt;

        }
        public int SaveAll()
        {
            var Rows = _adapter.Update(_dt);
            return Rows;
        }
    }
}
