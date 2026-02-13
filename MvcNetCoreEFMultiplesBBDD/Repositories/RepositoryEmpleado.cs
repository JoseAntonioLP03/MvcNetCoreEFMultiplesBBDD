using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using MvcNetCoreEFMultiplesBBDD.Data;
using MvcNetCoreEFMultiplesBBDD.Models;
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
#endregion


namespace MvcNetCoreEFMultiplesBBDD.Repositories
{
    public class RepositoryEmpleado
    {
        private EmpleadosContext context;

        public RepositoryEmpleado(EmpleadosContext context)
        {
            this.context = context;
        }
        public async Task<List<EmpleadosModel>> GetEmpleadosAsync()
        {
            var consulta
                = from datos in this.context.Empleados
                  select datos;
            return await consulta.ToListAsync();
        }

        public async Task<EmpleadosModel> GetEmpleadoDetailsAsync(int id)
        {
            var consulta = from datos in this.context.Empleados
                           where datos.IdEmpleado == id
                            select datos;
            return await consulta.FirstOrDefaultAsync();
        }

    }
}
