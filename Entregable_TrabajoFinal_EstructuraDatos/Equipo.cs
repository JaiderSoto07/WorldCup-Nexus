using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entregable_TrabajoFinal_EstructuraDatos
{
	public class Equipo
	{
		public string Nombre { get; set; }
		public string Grupo { get; set; }
		public string Pais { get; set; }

		public ArbolJugadoresBST ArbolJugadores { get; set; }

		public Equipo(string nombre, string grupo, string pais)
		{
			Nombre = nombre;
			Grupo = grupo;
			Pais = pais;
			ArbolJugadores = new ArbolJugadoresBST();
		}

	}
}
