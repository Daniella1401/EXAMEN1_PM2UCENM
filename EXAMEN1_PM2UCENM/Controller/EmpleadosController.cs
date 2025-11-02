using EXAMEN1_PM2UCENM.Model;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EXAMEN1_PM2UCENM.Controller
{
    public class EmpleadosController
    {
        readonly SQLiteAsyncConnection _connection;

        public EmpleadosController()
        {
            SQLite.SQLiteOpenFlags extensiones = SQLiteOpenFlags.ReadWrite |
                SQLiteOpenFlags.Create |
                SQLiteOpenFlags.SharedCache;

            _connection = new SQLiteAsyncConnection(Path.Combine(FileSystem.AppDataDirectory, "EXAMEN1.db3"), extensiones);

            _connection.CreateTableAsync<Empleados>();
        }

        public async Task<int> GuardarEmpleado(Model.Empleados personas)
        {
            if (personas.Id == 0)
            {
                return await _connection.InsertAsync(personas);
            }
            else
            {
                return await _connection.UpdateAsync(personas);
            }
        }

        public async Task<List<Model.Empleados>> GetListaEmpleados()
        {
            return await _connection.Table<Model.Empleados>().ToListAsync();
        }
    }
}
