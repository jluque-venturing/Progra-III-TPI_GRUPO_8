using Datos;
using Entidades;
using System;
using System.Data;

namespace Negocio
{
    public class NegocioTurno
    {
        private DaoTurno daoTurno = new DaoTurno();

        public DataTable getTurnosMedico(string legajo)
        {
            return daoTurno.getTurnosMedico(legajo);
        }

        public DataTable filtrarTurnosDelMedico(string legajo, DateTime? desde, DateTime? hasta, string estado, string texto)
        {
            string textoDesde = desde.HasValue ? desde.Value.ToString("yyyy-MM-dd") : "";
            string textoHasta = hasta.HasValue ? hasta.Value.ToString("yyyy-MM-dd") : "";
            return daoTurno.filtrarTurnosDelMedico(legajo, textoDesde, textoHasta, estado, texto);
        }

        public bool agregarTurnoSiEstaLibre(Turno t)
        {
            int filasAgregadas = 0;

            if (!daoTurno.existeTurno(t))/*si no existe turno en esta fecha y este horario*/
            {
                filasAgregadas = daoTurno.agregarTurno(t);
            }

            return filasAgregadas == 1;
        }

        public bool cargarAsistencia(Turno t)
        {
            return daoTurno.cargarAsistencia(t) == 1;
        }

      
        public DataTable buscarTurnos(string texto)
        {
            return daoTurno.buscarTurnos(texto);
        }

        public DataTable filtrarTurnosDeTodosLosMedicos(string texto, DateTime? desde, DateTime? hasta, string idEspecialidad)
        {
            string textoDesde = desde.HasValue ? desde.Value.ToString("yyyy-MM-dd") : "";
            string textoHasta = hasta.HasValue ? hasta.Value.ToString("yyyy-MM-dd") : "";
            return daoTurno.filtrarTurnosDeTodosLosMedicos(texto, textoDesde, textoHasta, idEspecialidad);
        }
    }//Daina es capaz de leer esto :3
}