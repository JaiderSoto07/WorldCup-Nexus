using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entregable_TrabajoFinal_EstructuraDatos
{
	public class GrafoDirigido
	{
		private Dictionary<int, NodoPartido> nodos = new Dictionary<int, NodoPartido>();

		public void AgregarNodo(NodoPartido nodo)
		{
			nodos[nodo.Id] = nodo;
		}

		public void AgregarArista(int desdeId, int haciaId)
		{
			if (nodos.ContainsKey(desdeId) && nodos.ContainsKey(haciaId))
				nodos[desdeId].Siguientes.Add(haciaId);
		}

		public void SimularTorneo()
		{
			// Calculamos el grado de entrada (cuántos partidos apuntan a cada nodo)
			var gradosEntrada = new Dictionary<int, int>();
			foreach (var id in nodos.Keys)
				gradosEntrada[id] = 0;

			foreach (var nodo in nodos.Values)
				foreach (var sig in nodo.Siguientes)
					gradosEntrada[sig]++;

			// Cola de nodos sin dependencias (grado de entrada = 0)
			var cola = new Queue<int>();
			foreach (var kv in gradosEntrada)
				if (kv.Value == 0)
					cola.Enqueue(kv.Key);

			// Procesar en orden
			while (cola.Count > 0)
			{
				int idActual = cola.Dequeue();
				var nodo = nodos[idActual];

				if (nodo.EquipoA != null && nodo.EquipoB != null)
				{
					SimularPartido(nodo);
					// Propagar ganador a los nodos siguientes
					foreach (int sigId in nodo.Siguientes)
					{
						var sig = nodos[sigId];
						if (sig.EquipoA == null)
							sig.EquipoA = nodo.Ganador;
						else
							sig.EquipoB = nodo.Ganador;

						// Reducir grado de entrada del nodo siguiente
						gradosEntrada[sigId]--;
						if (gradosEntrada[sigId] == 0)
							cola.Enqueue(sigId);
					}
				}
			}
		}

		private void SimularPartido(NodoPartido nodo)
		{
			Console.WriteLine($"\n--- {nodo.Nombre} ---");
			var partido = new Partido(nodo.EquipoA, nodo.EquipoB);
			partido.Simular();

			if (partido.GolesA > partido.GolesB)
				nodo.Ganador = nodo.EquipoA;
			else if (partido.GolesB > partido.GolesA)
				nodo.Ganador = nodo.EquipoB;
			else
			{
				Random rnd = new Random();
				nodo.Ganador = rnd.Next(2) == 0 ? nodo.EquipoA : nodo.EquipoB;
				Console.WriteLine($"Empate, penales: gana {nodo.Ganador.Nombre}");
			}
			Console.WriteLine($"Ganador: {nodo.Ganador.Nombre}");

			HistorialPartidos.Agregar($"{nodo.Nombre}: {nodo.EquipoA.Nombre} vs {nodo.EquipoB.Nombre} - Ganó {(nodo.Ganador == nodo.EquipoA ? nodo.EquipoA.Nombre : nodo.EquipoB.Nombre)}");
		}

		public void MostrarCampeon()
		{
			var final = nodos.Values.FirstOrDefault(n => n.Siguientes.Count == 0);
			if (final != null && final.Ganador != null)
				Console.WriteLine($"\n CAMPEÓN: {final.Ganador.Nombre}");
		}
		public static GrafoDirigido ConstruirGrafoEliminatorias(List<Equipo> clasificados)
		{
			if (clasificados.Count != 8)
				throw new ArgumentException("Se requieren exactamente 8 equipos clasificados");

			var grafo = new GrafoDirigido();
			int nextId = 1;

			// Orden esperado de clasificados: [1A, 2A, 1B, 2B, 1C, 2C, 1D, 2D]
			int[,] cruces = { { 0, 3 }, { 2, 1 }, { 4, 7 }, { 6, 5 } };

			// 1. Crear nodos de cuartos (4 partidos)
			List<int> cuartosIds = new List<int>();
			for (int i = 0; i < 4; i++)
			{
				var nodo = new NodoPartido
				{
					Id = nextId++,
					Nombre = $"Cuartos {i + 1}",
					EquipoA = clasificados[cruces[i, 0]],
					EquipoB = clasificados[cruces[i, 1]]
				};
				grafo.AgregarNodo(nodo);
				cuartosIds.Add(nodo.Id);
			}

			// 2. Crear nodos de semifinales (2 partidos)
			List<int> semisIds = new List<int>();
			for (int i = 0; i < 2; i++)
			{
				var nodo = new NodoPartido { Id = nextId++, Nombre = $"Semifinal {i + 1}" };
				grafo.AgregarNodo(nodo);
				semisIds.Add(nodo.Id);
			}

			// 3. Crear nodo final
			var final = new NodoPartido { Id = nextId++, Nombre = "FINAL" };
			grafo.AgregarNodo(final);

			// 4. Conectar aristas (grafo dirigido)
			// Cuartos 0 y 1 → Semifinal 0
			grafo.AgregarArista(cuartosIds[0], semisIds[0]);
			grafo.AgregarArista(cuartosIds[1], semisIds[0]);
			// Cuartos 2 y 3 → Semifinal 1
			grafo.AgregarArista(cuartosIds[2], semisIds[1]);
			grafo.AgregarArista(cuartosIds[3], semisIds[1]);
			// Semifinales → Final
			grafo.AgregarArista(semisIds[0], final.Id);
			grafo.AgregarArista(semisIds[1], final.Id);

			return grafo;
		}
	}
}
