using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entregable_TrabajoFinal_EstructuraDatos
{
	public class Partido
	{
		public Equipo EquipoA { get; set; }
		public Equipo EquipoB { get; set; }
		public int GolesA { get; set; }
		public int GolesB { get; set; }

		public Partido(Equipo a, Equipo b)
		{
			EquipoA = a;
			EquipoB = b;
		}

		public void Simular()
		{
			Random rnd = new Random();
			GolesA = rnd.Next(0, 6);  
			GolesB = rnd.Next(0, 6);
			Console.WriteLine($"{EquipoA.Nombre} {GolesA} - {GolesB} {EquipoB.Nombre}");
		}

		public int PuntosA => GolesA > GolesB ? 3 : (GolesA == GolesB ? 1 : 0);
		public int PuntosB => GolesB > GolesA ? 3 : (GolesB == GolesA ? 1 : 0);
	}
}
