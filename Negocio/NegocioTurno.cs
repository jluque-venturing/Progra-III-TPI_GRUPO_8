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

        // desde/hasta come from TextMode="Date" textboxes: "yyyy-MM-dd" or "" (no date filter)
        public DataTable filtrarTurnosDelMedico(string legajo, string desde, string hasta, string estado, string texto)
        {
            return daoTurno.filtrarTurnosDelMedico(legajo, desde, hasta, estado, texto);
        }

        public enum ResultadoAsignacion
        {
            Asignado,
            MedicoOcupado,
            PacienteOcupado,
            ErrorAlGuardar
        }

        public ResultadoAsignacion agregarTurnoSiEstaLibre(Turno t)
        {
            if (daoTurno.existeTurno(t))/*si ya existe turno del médico en esta fecha y este horario*/
            {
                return ResultadoAsignacion.MedicoOcupado;
            }

            if (daoTurno.existeTurnoPaciente(t.getIdPaciente(), t.getFecha(), t.getHora()))
            {
                return ResultadoAsignacion.PacienteOcupado;
            }

            if (daoTurno.agregarTurno(t) == 1)
            {
                return ResultadoAsignacion.Asignado;
            }
            return ResultadoAsignacion.ErrorAlGuardar;
        }

        public bool cargarAsistencia(Turno t)
        {
            return daoTurno.cargarAsistencia(t) == 1;
        }

      
        public DataTable buscarTurnos(string texto)
        {
            return daoTurno.buscarTurnos(texto);
        }

        // desde/hasta come from TextMode="Date" textboxes: "yyyy-MM-dd" or "" (no date filter)
        public DataTable filtrarTurnosDeTodosLosMedicos(string texto, string desde, string hasta, string idEspecialidad)
        {
            return daoTurno.filtrarTurnosDeTodosLosMedicos(texto, desde, hasta, idEspecialidad);
        }
    }//Daina es capaz de leer esto :3
}