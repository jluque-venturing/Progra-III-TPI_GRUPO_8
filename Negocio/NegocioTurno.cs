using Datos;
using Entidades;
using System;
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

        public DataTable filtrarPorFechas(string legajo, DateTime? desde, DateTime? hasta, string estado, string texto)
        {
            string textoDesde = desde.HasValue ? desde.Value.ToString("yyyy-MM-dd") : "";
            string textoHasta = hasta.HasValue ? hasta.Value.ToString("yyyy-MM-dd") : "";
            return dao.filtrarPorFechas(legajo, textoDesde, textoHasta, estado, texto);
        }

        public bool agregarTurno(Turno t)
        {
            int filas = 0;

            if (!dao.existeTurno(t))
            {
                filas = dao.agregarTurno(t);
            }

            return filas == 1;
        }

        public bool cargarAsistencia(Turno t)
        {
            return dao.cargarAsistencia(t) == 1;
        }

        /*
            Este metodo se comunica con la capa de presentacion de DaoTurno.
         */
        public DataTable buscarTurnos(string texto)
        {
            return dao.buscarTurnos(texto);
        }

        public DataTable filtrarTurnos(string texto, DateTime? desde, DateTime? hasta, string idEspecialidad)
        {
            string textoDesde = desde.HasValue ? desde.Value.ToString("yyyy-MM-dd") : "";
            string textoHasta = hasta.HasValue ? hasta.Value.ToString("yyyy-MM-dd") : "";
            return dao.filtrarTurnos(texto, textoDesde, textoHasta, idEspecialidad);
        }
    }
}