using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entregable_TrabajoFinal_EstructuraDatos
{
    public class HeapJugadores
    {
        private List<Jugador> heap;

        public HeapJugadores()
        {
            heap = new List<Jugador>();
        }

        public void Insertar(Jugador jugador)
        {
            heap.Add(jugador);

            HeapifyUp(heap.Count - 1);
        }

        private void HeapifyUp(int index)
        {
            while (index > 0)
            {
                int padre = (index - 1) / 2;

                if (heap[index].CalcularRendimiento()
                    <=
                    heap[padre].CalcularRendimiento())
                {
                    break;
                }

                Intercambiar(index, padre);

                index = padre;
            }
        }

        private void Intercambiar(int a, int b)
        {
            Jugador temp = heap[a];
            heap[a] = heap[b];
            heap[b] = temp;
        }

        public Jugador ObtenerMejorJugador()
        {
            if (heap.Count == 0)
            {
                return null;
            }

            return heap[0];
        }


    }
}
