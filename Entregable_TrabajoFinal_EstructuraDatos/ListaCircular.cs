using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entregable_TrabajoFinal_EstructuraDatos
{
	public class ListaCircularEquipos
	{
		private NodoEquipo cabeza;
		public void AgregarEquipo(Equipo equipo)
		{
			NodoEquipo nuevoNodo = new NodoEquipo(equipo);

			if (cabeza == null)
			{
				cabeza = nuevoNodo;
				cabeza.Siguiente = cabeza;
			}
			else
			{
				NodoEquipo actual = cabeza;

				while (actual.Siguiente != cabeza)
				{
					actual = actual.Siguiente;
				}

				actual.Siguiente = nuevoNodo;
				nuevoNodo.Siguiente = cabeza;
			}
		}

		public void MostrarEquipos()
		{
			if (cabeza == null)
			{
				Console.WriteLine("\nNo hay equipos registrados.");
				return;
			}

			NodoEquipo actual = cabeza;

			Console.WriteLine("\n========== EQUIPOS ==========");

			do
			{
				Console.WriteLine(
					$"Equipo: {actual.Datos.Nombre} | " +
					$"Grupo: {actual.Datos.Grupo} | " +
					$"País: {actual.Datos.Pais}"
				);

				actual = actual.Siguiente;

			} while (actual != cabeza);
		}

		public NodoEquipo BuscarEquipo(string nombre)
		{
			if (cabeza == null)
			{
				return null;
			}

			NodoEquipo actual = cabeza;

			do
			{
				if (actual.Datos.Nombre.ToLower() == nombre.ToLower())
				{
					return actual;
				}

				actual = actual.Siguiente;

			} while (actual != cabeza);

			return null;
		}

		public void BuscarJugadorEnEquipo(string nombreEquipo, int dorsal)
		{
			NodoEquipo equipoEncontrado = BuscarEquipo(nombreEquipo);

			if (equipoEncontrado != null)
			{
				equipoEncontrado.Datos.ArbolJugadores.BuscarJugador(dorsal);
			}
			else
			{
				Console.WriteLine("Equipo no encontrado.");
			}
		}

		public void MostrarJugadoresEquipo(string nombreEquipo)
		{
			NodoEquipo equipoEncontrado = BuscarEquipo(nombreEquipo);

			if (equipoEncontrado != null)
			{
				equipoEncontrado.Datos.ArbolJugadores.MostrarInorden();
			}
		}

        public HeapJugadores[] ConstruirHeaps()
        {
            HeapJugadores[] heaps =
                new HeapJugadores[12];

            // CREAR LOS 11 HEAPS
            for (int i = 1; i <= 11; i++)
            {
                heaps[i] = new HeapJugadores();
            }

            if (cabeza == null)
            {
                return heaps;
            }

            NodoEquipo actual = cabeza;

            do
            {
                actual.Datos
                      .ArbolJugadores
                      .LlenarHeapsPorDorsal(heaps);

                actual = actual.Siguiente;

            } while (actual != cabeza);

            return heaps;
        }

		public List<Equipo> ObtenerListaEquipos()
		{
			List<Equipo> equipos = new List<Equipo>();
			if (cabeza == null) return equipos;
			NodoEquipo actual = cabeza;
			do
			{
				equipos.Add(actual.Datos);
				actual = actual.Siguiente;
			} while (actual != cabeza);
			return equipos;
		}

	}
}
