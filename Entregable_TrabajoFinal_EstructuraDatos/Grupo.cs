using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entregable_TrabajoFinal_EstructuraDatos
{
	public class Grupo
	{
		public string Nombre { get; set; }
		public List<Equipo> Equipos { get; set; }
		private Dictionary<Equipo, int> Puntos { get; set; }
		private Dictionary<Equipo, int> GolesFavor { get; set; }
		private Dictionary<Equipo, int> GolesContra { get; set; }

		public Grupo(string nombre, List<Equipo> equipos)
		{
			Nombre = nombre;
			Equipos = equipos;
			Puntos = new Dictionary<Equipo, int>();
			GolesFavor = new Dictionary<Equipo, int>();
			GolesContra = new Dictionary<Equipo, int>();

			foreach (var e in equipos)
			{
				Puntos[e] = 0;
				GolesFavor[e] = 0;
				GolesContra[e] = 0;
			}
		}
		public void SimularGrupo()
		{
			Console.WriteLine($"\n===== GRUPO {Nombre} =====");
			// Todos contra todos (una sola ronda)
			for (int i = 0; i < Equipos.Count; i++)
			{
				for (int j = i + 1; j < Equipos.Count; j++)
				{
					Partido p = new Partido(Equipos[i], Equipos[j]);
					p.Simular();
					HistorialPartidos.Agregar($"Grupo {Nombre}: {p.EquipoA.Nombre} " +
			(p.GolesA > p.GolesB ? "Ganó" : (p.GolesA == p.GolesB ? "Empató" : "Perdió")) +
			$" vs {p.EquipoB.Nombre} " +
			(p.GolesB > p.GolesA ? "Ganó" : (p.GolesB == p.GolesA ? "Empató" : "Perdió")));


					// Sumar puntos
					Puntos[Equipos[i]] += p.PuntosA;
					Puntos[Equipos[j]] += p.PuntosB;

					// Sumar goles
					GolesFavor[Equipos[i]] += p.GolesA;
					GolesContra[Equipos[i]] += p.GolesB;
					GolesFavor[Equipos[j]] += p.GolesB;
					GolesContra[Equipos[j]] += p.GolesA;
				}
			}
			MostrarTabla();
		}
		private void MostrarTabla()
		{
			Console.WriteLine($"\nTabla Grupo {Nombre}:");
			Console.WriteLine("Equipo\t\t\tPts\tGF\tGC\tDG");
			var ordenados = Equipos.OrderByDescending(e => Puntos[e])
								   .ThenByDescending(e => GolesFavor[e] - GolesContra[e])
								   .ThenByDescending(e => GolesFavor[e])
								   .ToList();
			foreach (var e in ordenados)
			{
				int dg = GolesFavor[e] - GolesContra[e];
				Console.WriteLine($"{e.Nombre,-20}\t{Puntos[e]}\t{GolesFavor[e]}\t{GolesContra[e]}\t{dg}");
			}
		}
		public List<Equipo> ObtenerClasificados(int cantidad = 2)
		{
			var ordenados = Equipos.OrderByDescending(e => Puntos[e])
								   .ThenByDescending(e => GolesFavor[e] - GolesContra[e])
								   .ThenByDescending(e => GolesFavor[e])
								   .ToList();
			return ordenados.Take(cantidad).ToList();
		}
	}
}