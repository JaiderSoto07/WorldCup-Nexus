using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entregable_TrabajoFinal_EstructuraDatos
{
	public static class HistorialPartidos
	{
		private static List<string> resumenes = new List<string>();

		public static void Agregar(string resumen)
		{
			resumenes.Add(resumen);
		}

		public static List<string> ObtenerResumenes(string nombreEquipo)
		{
			return resumenes.Where(r => r.Contains(nombreEquipo)).ToList();
		}
	}
}
