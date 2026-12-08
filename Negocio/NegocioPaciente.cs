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
        public DataTable getTabla()
        {
            DaoPaciente dao = new DaoPaciente();
            return dao.getTablaPacientes();
        }
        public DataTable buscarPacientes(string filtro)
        {
            DaoPaciente dao = new DaoPaciente();
            return dao.buscarPacientes(filtro);
        }

        public DataTable getTablaProvincias()
        {
            DaoPaciente dao = new DaoPaciente();
            return dao.getTablaProvincias();
        }

        public DataTable getTablaLocalidades(string idProvincia)
        {
            DaoPaciente dao = new DaoPaciente();
            return dao.getTablaLocalidades(idProvincia);
        }

        public Paciente buscarPorDni(string dni)
        {
            DaoPaciente dao = new DaoPaciente();
            DataTable tabla = dao.getPacientePorDni(dni);

            if (tabla.Rows.Count == 0)
            {
                return null;
            }

            DataRow fila = tabla.Rows[0];
            Paciente p = new Paciente();
            p.setIdPaciente(fila["IdPaciente"].ToString());
            p.setDni(dni);
            p.setNombre(fila["Nombre"].ToString());
            p.setApellido(fila["Apellido"].ToString());
            p.setActivo(Convert.ToBoolean(fila["Activo"]));
            return p;
        }

        public bool agregarPaciente(Paciente p)
        {
            DaoPaciente dao = new DaoPaciente();

            if (dao.existePaciente(p.getDni()))
            {
                return false;
            }

            p.setIdPaciente(dao.generarIdPaciente());
            return dao.agregarPaciente(p) == 1;
        }

        public bool bajaPaciente(string dni)
        {
            DaoPaciente dao = new DaoPaciente();

            return dao.bajaPaciente(dni) == 1;
        }

        public bool modificarPaciente(Paciente p)
        {
            DaoPaciente dao = new DaoPaciente();

            return dao.modificarPaciente(p) == 1;
        }

        public DataTable filtrarPacientes(string filtro, string idProvincia, string sexo)
        {
            DaoPaciente dao = new DaoPaciente();
            return dao.filtrarPacientes(filtro, idProvincia, sexo);
        }
    }
}
