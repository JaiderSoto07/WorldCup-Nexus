using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entregable_TrabajoFinal_EstructuraDatos
{
	public class NodoJugador
	{
		public Jugador Datos;
		public NodoJugador Izquierda;
		public NodoJugador Derecha;

		public NodoJugador(Jugador datos)
		{
			Datos = datos;
			Izquierda = null;
			Derecha = null;
		}
	}
}
