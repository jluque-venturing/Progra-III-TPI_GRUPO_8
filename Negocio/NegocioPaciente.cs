using Datos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NegocioPaciente
    {
        DaoPaciente daoPaciente = new DaoPaciente();
        public DataTable getTabla()
        {
            return daoPaciente.getTablaPacientes();
        }
        public DataTable buscarPacientes(string filtro)
        {
            return daoPaciente.buscarPacientes(filtro);
        }

        public DataTable getTablaProvincias()
        {
            return daoPaciente.getTablaProvincias();
        }

        public DataTable getTablaLocalidades(string idProvincia)
        {
            return daoPaciente.getTablaLocalidades(idProvincia);
        }

        public Paciente buscarPorDni(string dni)
        {
            DataTable tabla = daoPaciente.getPacientePorDni(dni);

            if (tabla.Rows.Count == 0)
            {
                return null;
            }

            DataRow fila = tabla.Rows[0];
            Paciente p = new Paciente();
            p.setIdPaciente(fila["IdPaciente"].ToString());/*setea lo que haya en el campo de la fila*/
            p.setDni(dni);
            p.setNombre(fila["Nombre"].ToString());
            p.setApellido(fila["Apellido"].ToString());
            p.setActivo(Convert.ToBoolean(fila["Activo"]));
            return p;
        }

        public enum ResultadoAlta
        {
            Agregado,
            Reactivado,
            DniRepetido,
            ErrorAlGuardar
        }

        public ResultadoAlta agregarPaciente(Paciente p)
        {
            Paciente existente = buscarPorDni(p.getDni());

            if (existente != null)
            {
                if (existente.getActivo())
                {
                    return ResultadoAlta.DniRepetido;
                }

                // El DNI es de un paciente dado de baja: se reactiva con los datos nuevos
                if (daoPaciente.reactivarPaciente(p) == 1)
                {
                    return ResultadoAlta.Reactivado;
                }
                return ResultadoAlta.ErrorAlGuardar;
            }

            p.setIdPaciente(daoPaciente.generarIdPaciente());
            if (daoPaciente.agregarPaciente(p) == 1)
            {
                return ResultadoAlta.Agregado;
            }
            return ResultadoAlta.ErrorAlGuardar;
        }

        public bool bajaPaciente(string dni)
        {
            return daoPaciente.bajaPaciente(dni) == 1;
        }

        public bool modificarPaciente(Paciente p)
        {
            return daoPaciente.modificarPaciente(p) == 1;
        }

        public DataTable filtrarPacientes(string filtro, string idProvincia, string sexo)
        {
            return daoPaciente.filtrarPacientes(filtro, idProvincia, sexo);
        }
    }//Daina es capaz de leer esto :3
}
