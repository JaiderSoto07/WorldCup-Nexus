using Entregable_TrabajoFinal_EstructuraDatos;

ListaCircularEquipos lista = DatosEquipos.CargarEquipos();

lista.MostrarEquipos();

HeapJugadores[] heaps = lista.ConstruirHeaps();
Console.WriteLine("\n====== 11 IDEAL (Mejor jugador por dorsal) ======");
for (int i = 1; i <= 11; i++)
{
	Jugador mejor = heaps[i].ObtenerMejorJugador();
	if (mejor != null)
		Console.WriteLine(mejor);
}

List<Equipo> todos = lista.ObtenerListaEquipos();

var grupos = todos.GroupBy(e => e.Grupo).OrderBy(g => g.Key);

List<Grupo> gruposSimulados = new List<Grupo>();

foreach (var grupo in grupos)
{
	Grupo simulacion = new Grupo(grupo.Key, grupo.ToList());
	simulacion.SimularGrupo();
	gruposSimulados.Add(simulacion);
}

List<Equipo> clasificados = new List<Equipo>();
foreach (var g in gruposSimulados.OrderBy(g => g.Nombre))
{
	var clasif = g.ObtenerClasificados(2); // [0]=primero, [1]=segundo
	clasificados.Add(clasif[0]);
	clasificados.Add(clasif[1]);
}

Console.WriteLine("\n=== EQUIPOS CLASIFICADOS ===");
for (int i = 0; i < clasificados.Count; i++)
	Console.WriteLine($"{i + 1}. {clasificados[i].Nombre}");

GrafoDirigido grafo = GrafoDirigido.ConstruirGrafoEliminatorias(clasificados);
grafo.SimularTorneo();
grafo.MostrarCampeon();

Console.Write("\nIngresa el nombre del equipo para ver su trayectoria: ");
string ConsultarUsuario = Console.ReadLine();
var resumenesUsuario = HistorialPartidos.ObtenerResumenes(ConsultarUsuario);
Console.WriteLine($"\nTrayectoria de {ConsultarUsuario}:");
foreach (var g in resumenesUsuario)
	Console.WriteLine(g);

Console.WriteLine("\n¡Torneo finalizado!");



Console.WriteLine("\n\n=== 3. LISTADO DE JUGADORES DE UN EQUIPO (RECORRIDO INORDEN POR DORSAL) ===");
Console.Write("Ingrese el nombre del equipo para listar sus jugadores (ej. Real Madrid): ");
string nombreEquipo = Console.ReadLine();
lista.MostrarJugadoresEquipo(nombreEquipo);