using Datos;
using System.Data;

namespace Negocio
{
    public class NegocioTurno
    {
        private DaoTurno dao = new DaoTurno();

        public DataTable getTurnosMedico(string legajo)
        {
            return dao.getTurnosMedico(legajo);
        }
    }
}