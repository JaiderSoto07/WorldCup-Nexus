using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entregable_TrabajoFinal_EstructuraDatos
{
	public class NodoPartido
	{
		public int Id { get; set; }
		public string Nombre { get; set; }
		public Equipo EquipoA { get; set; }
		public Equipo EquipoB { get; set; }
		public Equipo Ganador { get; set; }
		public List<int> Siguientes { get; set; } = new List<int>(); // IDs de los nodos siguientes (normalmente 1)
	}
}
