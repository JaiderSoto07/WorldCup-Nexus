using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entregable_TrabajoFinal_EstructuraDatos
{
	public class ArbolJugadoresBST
	{
		private NodoJugador raiz;

		public void InsertarJugador(Jugador jugador)
		{
			raiz = InsertarRecursivo(raiz, jugador);
		}

		private NodoJugador InsertarRecursivo(NodoJugador actual, Jugador jugador)
		{
			// Caso base
			if (actual == null)
			{
				return new NodoJugador(jugador);
			}

			// Ordenar por dorsal
			if (jugador.Dorsal < actual.Datos.Dorsal)
			{
				actual.Izquierda = InsertarRecursivo(actual.Izquierda, jugador);
			}
			else if (jugador.Dorsal > actual.Datos.Dorsal)
			{
				actual.Derecha = InsertarRecursivo(actual.Derecha, jugador);
			}
			else
			{
				Console.WriteLine("\nYa existe un jugador con ese dorsal.");
			}

			return actual;
		}

		public void MostrarInorden()
		{
			if (raiz == null)
			{
				Console.WriteLine("\nNo hay jugadores registrados.");
				return;
			}

			Console.WriteLine("\n====== JUGADORES ORDENADOS ======");

			Inorden(raiz);
		}

		private void Inorden(NodoJugador actual)
		{
			if (actual != null)
			{
				Inorden(actual.Izquierda);

				Console.WriteLine(
					$"Dorsal: {actual.Datos.Dorsal} | " +
					$"Nombre: {actual.Datos.Nombre} | " +
					$"Posición: {actual.Datos.Posicion} | " +
					$"Velocidad: {actual.Datos.Velocidad} | " +
					$"Peso: {actual.Datos.Peso} | " +
					$"Resistencia: {actual.Datos.Resistencia} | " +
					$"Disparo: {actual.Datos.Disparo} | " +
					$"Pase: {actual.Datos.Pase} | " +
					$"Rendimiento: {actual.Datos.CalcularRendimiento():F2}"
								);

				Inorden(actual.Derecha);
			}
		}

		public void BuscarJugador(int dorsal)
		{
			NodoJugador encontrado = BuscarRecursivo(raiz, dorsal);

			if (encontrado != null)
			{
				Console.WriteLine("\n====== JUGADOR ENCONTRADO ======");

				Console.WriteLine($"Nombre: {encontrado.Datos.Nombre}");
				Console.WriteLine($"Dorsal: {encontrado.Datos.Dorsal}");
				Console.WriteLine($"Posición: {encontrado.Datos.Posicion}");
				Console.WriteLine($"Velocidad: {encontrado.Datos.Velocidad}");
			}
			else
			{
				Console.WriteLine("\nJugador no encontrado.");
			}
		}

		private NodoJugador BuscarRecursivo(NodoJugador actual, int dorsal)
		{
			// Caso base
			if (actual == null || actual.Datos.Dorsal == dorsal)
			{
				return actual;
			}

			// Buscar izquierda
			if (dorsal < actual.Datos.Dorsal)
			{
				return BuscarRecursivo(actual.Izquierda, dorsal);
			}

			// Buscar derecha
			return BuscarRecursivo(actual.Derecha, dorsal);
		}



        public void LlenarHeapsPorDorsal(
    HeapJugadores[] heaps)
        {
            LlenarHeapsRecursivo(raiz, heaps);
        }

        private void LlenarHeapsRecursivo(
            NodoJugador actual,
            HeapJugadores[] heaps)
        {
            if (actual == null)
            {
                return;
            }

            // IZQUIERDA
            LlenarHeapsRecursivo(
                actual.Izquierda,
                heaps);

            // JUGADOR ACTUAL
            Jugador jugador = actual.Datos;

            int dorsal = jugador.Dorsal;

            // INSERTAR EN EL HEAP DEL DORSAL
            if (dorsal >= 1 && dorsal <= 11)
            {
                heaps[dorsal].Insertar(jugador);
            }

            // DERECHA
            LlenarHeapsRecursivo(
                actual.Derecha,
                heaps);
        }
    }
}
