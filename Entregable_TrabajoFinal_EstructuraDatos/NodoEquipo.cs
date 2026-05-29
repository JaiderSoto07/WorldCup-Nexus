using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entregable_TrabajoFinal_EstructuraDatos
{
	public class NodoEquipo
	{
		public Equipo Datos;
		public NodoEquipo Siguiente;

		public NodoEquipo(Equipo datos)
		{
			Datos = datos;
			Siguiente = null;
		}
	}
}
