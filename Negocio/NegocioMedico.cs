using Datos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Data;

namespace Negocio
{
    public class NegocioMedico
    {
        private DaoMedico daoMedico = new DaoMedico();
        private DaoTurno daoTurno = new DaoTurno();

        public DataTable getTabla()
        {
            return daoMedico.getTablaMedicos();
        }

        public DataTable buscarMedicos(string filtro)
        {
            return daoMedico.buscarMedicos(filtro);
        }

        public DataTable filtrarPorEspecialidad(string filtro, string idEspecialidad)
        {
            return daoMedico.filtrarPorEspecialidad(filtro, idEspecialidad);
        }

        public string nombreDelDia(DateTime fecha)
        {
            string[] dias = { "Domingo", "Lunes", "Martes", "Miercoles", "Jueves", "Viernes", "Sabado" };
            return dias[(int)fecha.DayOfWeek];/*convierte el dia de la semana de esa fecha, y luego la convierte
                                               en numero, para saber cual dia del array corresponde*/
        }

        public bool atiendeElDia(string legajo, DateTime fecha)
        {
            return daoMedico.atiendeElDia(legajo, nombreDelDia(fecha));
        }

        public List<string> horariosDisponibles(string legajo, DateTime fecha)
        {
            List<string> horariosLibres = new List<string>();

            DataTable horarioMedico = daoMedico.getHorarioMedicoDelDia(legajo, nombreDelDia(fecha));
            if (horarioMedico.Rows.Count == 0)
            {
                return horariosLibres;
            }

            TimeSpan horaInicio = (TimeSpan)horarioMedico.Rows[0]["HoraDesde"];
            TimeSpan horaFin = (TimeSpan)horarioMedico.Rows[0]["HoraHasta"];
            List<TimeSpan> horasOcupadas = obtenerHorasOcupadas(legajo, fecha);
            TimeSpan unaHora = TimeSpan.FromHours(1);

            bool esHoy = fecha.Date == DateTime.Today;
            int horaActual = DateTime.Now.Hour;

            TimeSpan hora = horaInicio;
            while (hora < horaFin)
            {
                bool yaPaso = esHoy && hora.Hours <= horaActual;/*si es hoy, solo se ofrecen horas futuras*/
                if (!yaPaso && !horasOcupadas.Contains(hora))
                {
                    horariosLibres.Add(hora.ToString(@"hh\:mm"));
                }
                hora = hora + unaHora;
            }

            return horariosLibres;
        }

        private List<TimeSpan> obtenerHorasOcupadas(string legajo, DateTime fecha)
        {
            List<TimeSpan> horasOcupadas = new List<TimeSpan>();
            DataTable turnosDelDia = daoTurno.getHorasOcupadas(legajo, fecha);

            foreach (DataRow fila in turnosDelDia.Rows)
            {
                horasOcupadas.Add((TimeSpan)fila["Hora"]);
            }

            return horasOcupadas;
        }

        public bool horarioValido(TimeSpan desde, TimeSpan hasta)
        {
            return hasta > desde;
        }

        public int agregarHorarioMedicoEnVariosDias(string legajo, List<string> dias, TimeSpan desde, TimeSpan hasta)
        {
            if (!horarioValido(desde, hasta))
            {
                return 0;
            }

            int diasAgregados = 0;

            foreach (string dia in dias)
            {
                if (daoMedico.atiendeElDia(legajo, dia))/*si el medico ya atiende en este día, va al siguiente*/
                {
                    continue;
                }

                bool seAgrego = daoMedico.agregarHorario(legajo, dia, desde, hasta);

                if (seAgrego)                                                        
                {
                    diasAgregados++;                                                        
                }
            }

            return diasAgregados;
        }

        public bool existeUsuario(string usuario)
        {
            if (string.IsNullOrWhiteSpace(usuario))
            {
                return false;
            }

            return daoMedico.existeUsuario(usuario.Trim());
        }

        public enum ResultadoAlta
        {
            Agregado,
            LegajoRepetido,
            DniRepetido,
            UsuarioRepetido,
            MedicoDadoDeBaja,
            Reactivado,
            ErrorAlGuardar
        }

        public ResultadoAlta agregarMedico(Medico m)
        {
            string legajo = m.getLegajo().Trim();
            string dni = m.getDni().Trim();
            bool tieneUsuario = !string.IsNullOrWhiteSpace(m.getUsuario());

            // Médicos (activos o dados de baja) que ya usan ese legajo o ese DNI
            DataTable existentes = daoMedico.getMedicosPorLegajoODni(legajo, dni);
            bool reactivar = false;

            if (existentes.Rows.Count > 0)
            {
                bool legajoActivo = false;
                bool dniActivo = false;

                foreach (DataRow fila in existentes.Rows)
                {
                    bool activo = Convert.ToBoolean(fila["Activo"]);
                    legajoActivo = legajoActivo || (activo && fila["Legajo"].ToString().Trim() == legajo);
                    dniActivo = dniActivo || (activo && fila["Dni"].ToString().Trim() == dni);
                }

                if (legajoActivo)
                {
                    return ResultadoAlta.LegajoRepetido;
                }

                if (dniActivo)
                {
                    return ResultadoAlta.DniRepetido;
                }

                // Solo se reactiva si es un único médico dado de baja con el mismo legajo y el mismo DNI
                reactivar = existentes.Rows.Count == 1
                    && existentes.Rows[0]["Legajo"].ToString().Trim() == legajo
                    && existentes.Rows[0]["Dni"].ToString().Trim() == dni;

                if (!reactivar)
                {
                    return ResultadoAlta.MedicoDadoDeBaja;
                }
            }

            if (tieneUsuario)
            {
                // Al reactivar, el usuario que el médico ya tenía no cuenta como repetido
                string usuarioActual = reactivar ? daoMedico.getUsuarioPorLegajo(legajo) : "";
                bool esSuUsuario = reactivar && string.Equals(m.getUsuario().Trim(), usuarioActual, StringComparison.OrdinalIgnoreCase);

                if (!esSuUsuario && daoMedico.existeUsuario(m.getUsuario().Trim()))
                {
                    return ResultadoAlta.UsuarioRepetido;
                }
            }

            if (reactivar)
            {
                if (daoMedico.reactivarMedico(m) > 0)
                {
                    return ResultadoAlta.Reactivado;
                }
                return ResultadoAlta.ErrorAlGuardar;
            }

            int filasAgregadas = daoMedico.agregarMedico(m);
            bool seGuardo = filasAgregadas > 0;
            if (seGuardo)
            {
                return ResultadoAlta.Agregado;
            }
            return ResultadoAlta.ErrorAlGuardar;
        }

        public DataTable getMedico(string legajo)
        {
            return daoMedico.getMedicoPorLegajo(legajo);
        }

        public DataTable getHorarios(string legajo)
        {
            return daoMedico.getHorarios(legajo);
        }

        public List<string> horariosDelMedico(string legajo)
        {
            List<TimeSpan> horas = new List<TimeSpan>();

            foreach (DataRow fila in daoMedico.getHorarios(legajo).Rows)
            {
                TimeSpan hora = (TimeSpan)fila["HoraDesde"];
                TimeSpan horaFin = (TimeSpan)fila["HoraHasta"];

                while (hora < horaFin)
                {
                    if (!horas.Contains(hora))
                    {
                        horas.Add(hora);
                    }
                    hora = hora + TimeSpan.FromHours(1);
                }
            }

            horas.Sort();

            List<string> horarios = new List<string>();
            foreach (TimeSpan hora in horas)
            {
                horarios.Add(hora.ToString(@"hh\:mm"));
            }
            return horarios;
        }

        public enum ResultadoModificacion
        {
            Modificado,
            MedicoNoEncontrado,
            DniRepetido,
            ErrorAlGuardar
        }

        public ResultadoModificacion modificarMedico(Medico m)
        {
            DataTable medicoOriginal = daoMedico.getMedicoPorLegajo(m.getLegajo());
            if (medicoOriginal.Rows.Count == 0)
            {
                return ResultadoModificacion.MedicoNoEncontrado;
            }

            // Solo se controla el DNI si se cambió; si es el mismo de antes, no está repetido.
            string dniOriginal = medicoOriginal.Rows[0]["Dni"].ToString().Trim();
            bool cambioElDni = dniOriginal != m.getDni();
            if (cambioElDni && daoMedico.existeDNI(m.getDni()))
            {
                return ResultadoModificacion.DniRepetido;
            }

            int filasModificadas = daoMedico.modificarMedico(m);
            if (filasModificadas == 1)
            {
                return ResultadoModificacion.Modificado;
            }
            return ResultadoModificacion.ErrorAlGuardar;
        }

        public bool modificarHorarios(string legajo, List<string> dias, TimeSpan desde, TimeSpan hasta)
        {
            if (!horarioValido(desde, hasta) || dias.Count == 0)
            {
                return false;
            }

            daoMedico.eliminarHorarios(legajo);

            int diasPedidos = dias.Count;
            int diasAgregados = agregarHorarioMedicoEnVariosDias(legajo, dias, desde, hasta);
            bool seAgregaronTodos = diasAgregados == diasPedidos;
            return seAgregaronTodos;
        }

        public bool bajaMedico(string legajo)
        {
            return daoMedico.bajaMedico(legajo) == 1;
        }

        public string getUsuario (string legajo)
        {
            return daoMedico.getUsuarioPorLegajo (legajo);
        }

        public enum ResultadoModificacionUsuario
        {
            Modificado,
            DatosIncompletos,
            UsuarioRepetido,
            ErrorAlGuardar
        }

        public ResultadoModificacionUsuario modificarUsuario (string legajo, string usuario, string clave)
        {
            bool faltanDatos = string.IsNullOrWhiteSpace(legajo) || string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(clave);
            if (faltanDatos)
            {
                return ResultadoModificacionUsuario.DatosIncompletos;
            }

            usuario = usuario.Trim();
            string usuarioOriginal = daoMedico.getUsuarioPorLegajo(legajo);

            bool cambioElUsuario = !string.Equals(usuario, usuarioOriginal, StringComparison.OrdinalIgnoreCase);/*comparar ignorando mayusculas*/
            if (cambioElUsuario && daoMedico.existeUsuario(usuario))
            {
                return ResultadoModificacionUsuario.UsuarioRepetido;
            }

            int filasModificadas = daoMedico.modificarUsuario(legajo, usuario, clave);
            bool seGuardo = filasModificadas > 0;
            if (seGuardo)
            {
                return ResultadoModificacionUsuario.Modificado;
            }
            return ResultadoModificacionUsuario.ErrorAlGuardar;
        }

        //Daina es capaz de leer esto :3
    }
}
