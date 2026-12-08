using Datos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Data;

namespace Negocio
{
    public class NegocioMedico
    {
        private DaoMedico dao = new DaoMedico();

        public DataTable getTabla()
        {
            return dao.getTablaMedicos();
        }

        public DataTable buscarMedicos(string filtro)
        {
            return dao.buscarMedicos(filtro);
        }

        public DataTable filtrarPorEspecialidad(string filtro, string idEspecialidad)
        {
            return dao.filtrarPorEspecialidad(filtro, idEspecialidad);
        }

        public string nombreDelDia(DateTime fecha)
        {
            string[] dias = { "Domingo", "Lunes", "Martes", "Miercoles", "Jueves", "Viernes", "Sabado" };
            return dias[(int)fecha.DayOfWeek];
        }

        public bool atiendeElDia(string legajo, DateTime fecha)
        {
            return dao.atiendeElDia(legajo, nombreDelDia(fecha));
        }

        public List<string> horariosDisponibles(string legajo, DateTime fecha)
        {
            List<string> libres = new List<string>();
            DataTable horario = dao.getHorarioDelDia(legajo, nombreDelDia(fecha));
            if (horario.Rows.Count == 0) return libres;

            List<TimeSpan> ocupadas = new List<TimeSpan>();
            foreach (DataRow f in new DaoTurno().getHorasOcupadas(legajo, fecha).Rows)
                ocupadas.Add((TimeSpan)f["Hora"]);

            TimeSpan desde = (TimeSpan)horario.Rows[0]["HoraDesde"];
            TimeSpan hasta = (TimeSpan)horario.Rows[0]["HoraHasta"];

            for (TimeSpan h = desde; h < hasta; h = h.Add(TimeSpan.FromHours(1)))
                if (!ocupadas.Contains(h))
                    libres.Add(h.ToString(@"hh\:mm"));

            return libres;
        }

        public bool horarioValido(TimeSpan desde, TimeSpan hasta)
        {
            return hasta > desde;
        }

        public int agregarHorarios(string legajo, List<string> dias, TimeSpan desde, TimeSpan hasta)
        {
            if (!horarioValido(desde, hasta))
            {
                return 0;
            }

            int cantidad = 0;

            foreach (string dia in dias)
            {
                if (dao.atiendeElDia(legajo, dia))
                {
                    continue;
                }

                if (dao.agregarHorario(legajo, dia, desde, hasta))
                {
                    cantidad++;
                }
            }

            return cantidad;
        }

        public bool existeUsuario(string usuario)
        {
            if (string.IsNullOrWhiteSpace(usuario))
            {
                return false;
            }

            return dao.existeUsuario(usuario.Trim());
        }

        public int agregarMedico(Entidades.Medico m)
        {
            if (dao.existeLegajo(m.getLegajo().Trim()))
            {
                return -2;
            }

            if (dao.existeDNI(m.getDni().Trim()))
            {
                return -3;
            }

            if (!string.IsNullOrWhiteSpace(m.getUsuario()) &&
                dao.existeUsuario(m.getUsuario().Trim()))
            {
                return -1;
            }

            return dao.agregarMedico(m);
        }

        public DataTable getMedico(string legajo)
        {
            return dao.getMedicoPorLegajo(legajo);
        }

        public DataTable getHorarios(string legajo)
        {
            return dao.getHorarios(legajo);
        }

        public bool modificarMedico(Medico m)
        {
            DataTable actual = dao.getMedicoPorLegajo(m.getLegajo());
            if (actual.Rows.Count == 0)
            {
                return false;
            }

            string dniActual = actual.Rows[0]["Dni"].ToString().Trim();
            if (dniActual != m.getDni() && dao.existeDNI(m.getDni()))
            {
                return false;
            }

            return dao.modificarMedico(m) == 1;
        }

        public bool modificarHorarios(string legajo, List<string> dias, TimeSpan desde, TimeSpan hasta)
        {
            if (!horarioValido(desde, hasta) || dias.Count == 0)
            {
                return false;
            }

            dao.eliminarHorarios(legajo);
            return agregarHorarios(legajo, dias, desde, hasta) == dias.Count;
        }

        public bool bajaMedico(string legajo)
        {
            return dao.bajaMedico(legajo) == 1;
        }

        public string getUsuario (string legajo)
        {
            return dao.getUsuarioPorLegajo (legajo);
        }

        public int modificarUsuario (string legajo, string usuario, string clave)
        {
            if (string.IsNullOrWhiteSpace(legajo) || string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(clave))
            {
                return 0;
            }

            usuario = usuario.Trim();
            string usuarioActual = dao.getUsuarioPorLegajo(legajo);

            if (!string.Equals(usuario, usuarioActual, StringComparison.OrdinalIgnoreCase) && dao.existeUsuario(usuario))
            {
                return -1;
            }

            return dao.modificarUsuario(legajo, usuario, clave);
        }


    }
}
