using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entregable_TrabajoFinal_EstructuraDatos
{
	public class Jugador
	{
		public string Nombre { get; set; }
		public int Dorsal { get; set; }
		public string Posicion { get; set; }
		public int Velocidad { get; set; }
		public int Peso { get; set; }
		public int Resistencia { get; set; }
		public int Disparo { get; set; }
		public int Pase { get; set; }

		public Jugador(string nombre,int dorsal,string posicion,
		int velocidad,int peso,int resistencia,int disparo,int pase)
		{
			if (dorsal <= 0)
			{
				throw new ArgumentException("El dorsal debe ser mayor que 0.");
			}

			if (velocidad < 0 || velocidad > 100)
			{
				throw new ArgumentException("Velocidad inválida.");
			}

			if (resistencia < 0 || resistencia > 100)
			{
				throw new ArgumentException("Resistencia inválida.");
			}

			if (disparo < 0 || disparo > 100)
			{
				throw new ArgumentException("Disparo inválido.");
			}
			if (pase < 0 || pase > 100)
			{
				throw new ArgumentException("Pase inválido.");
			}
			Nombre = nombre;
			Dorsal = dorsal;
			Posicion = posicion;
			Velocidad = velocidad;
			Peso = peso;
			Resistencia = resistencia;
			Disparo = disparo;
			Pase = pase;
		}
		public double CalcularRendimiento()
		{
			return (Velocidad + Resistencia + Disparo + Pase) / 4.0;
		}
        public override string ToString()
        {
            return $"{Dorsal} - {Nombre} ({Posicion}) " +
                   $"Rendimiento: {CalcularRendimiento():F2}";
        }
    }

}
