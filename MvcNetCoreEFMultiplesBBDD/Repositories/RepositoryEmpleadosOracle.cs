using Microsoft.EntityFrameworkCore;
using MvcNetCoreEFMultiplesBBDD.Data;
using MvcNetCoreEFMultiplesBBDD.Models;
using Oracle.ManagedDataAccess.Client;
using System.Data;

#region PROCEDURES
//CREATE VIEW V_EMPLEADOS 
//AS
//	SELECT E.EMP_NO AS IDEMPLEADO,
//    E.APELLIDO, E.OFICIO, E.SALARIO,
//    D.DEPT_NO AS IDDEPARTAMENTO,
//    D.DNOMBRE AS NOMBRE,
//    D.LOC AS LOCALIDAD
//	FROM EMP AS E INNER JOIN DEPT AS D ON
//	E.DEPT_NO = D.DEPT_NO
//GO

//create procedure SP_ALL_VEMPLEADOS
//as
//	select * from V_EMPLEADOS
//go
#endregion
namespace MvcNetCoreEFMultiplesBBDD.Repositories
{
    public class RepositoryEmpleadosOracle : IRepositoryEmpleados
    {
        private EmpleadosContext context;

        public RepositoryEmpleadosOracle(EmpleadosContext context)
        {
            this.context = context;
        }

        public async Task CreateEmpleadoAsync(string apellido, string oficio, int salario, int direccion, int comision, int nDept)
        {
            string sql = "begin ";
            sql += " INSERT_EMP(:p_apellido, :p_oficio, :p_salario, :p_dir, :p_comision, :p_ndept); ";
            sql += " end;";
            OracleParameter pamApe = new OracleParameter();
            pamApe.ParameterName = "p_apellido";
            pamApe.Value = apellido;
            OracleParameter pamOf = new OracleParameter();
            pamOf.ParameterName = "p_oficio";
            pamOf.Value = oficio;
            OracleParameter pamSal = new OracleParameter();
            pamSal.ParameterName = "p_salario";
            pamSal.Value = salario;
            OracleParameter pamDir = new OracleParameter();
            pamDir.ParameterName = "p_dir";
            pamDir.Value = direccion;
            OracleParameter pamCom = new OracleParameter();
            pamCom.ParameterName = "p_comision";
            pamCom.Value = comision;
            OracleParameter pamDep = new OracleParameter();
            pamDep.ParameterName = "p_ndept";
            pamDep.Value = nDept;
            await this.context.Database.ExecuteSqlRawAsync(sql, pamApe, pamOf, pamSal, pamDir, pamCom, pamDep);
        }

        public async Task<EmpleadosModel> GetEmpleadoDetailsAsync(int id)
        {
            var consulta = from datos in this.context.Empleados
                           where datos.IdEmpleado == id
                           select datos;
            return await consulta.FirstOrDefaultAsync();

        }

        public async Task<List<EmpleadosModel>> GetEmpleadosAsync()
        {
            string sql = "begin";
            sql += " SP_ALL_VEMPLEADOS (:p_cursor_empleados); ";
            sql += "end;";
            OracleParameter pamCursor = new OracleParameter();
            pamCursor.ParameterName = "p_cursor_empleados";
            pamCursor.Value = null;
            pamCursor.Direction = ParameterDirection.Output;
            //INDICAMOS EL TIPO DE ORACLE
            pamCursor.OracleDbType = OracleDbType.RefCursor;
            var consulta = this.context.Empleados.FromSqlRaw(sql, pamCursor);
            return await consulta.ToListAsync();
        }
    }
}
