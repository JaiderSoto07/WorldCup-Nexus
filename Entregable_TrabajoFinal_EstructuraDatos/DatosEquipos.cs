using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entregable_TrabajoFinal_EstructuraDatos
{
	public static class DatosEquipos
	{
		public static ListaCircularEquipos CargarEquipos()
		{
			ListaCircularEquipos lista = new ListaCircularEquipos();

			Equipo madrid = new Equipo("Real Madrid", "A", "España");
			madrid.ArbolJugadores.InsertarJugador(new Jugador("Courtois", 1, "Arquero", 50, 95, 92, 40, 60));
			madrid.ArbolJugadores.InsertarJugador(new Jugador("Carvajal", 2, "Defensa", 85, 78, 88, 75, 82));
			madrid.ArbolJugadores.InsertarJugador(new Jugador("Militao", 3, "Defensa", 82, 84, 90, 65, 70));
			madrid.ArbolJugadores.InsertarJugador(new Jugador("Rudiger", 4, "Defensa", 79, 88, 91, 68, 72));
			madrid.ArbolJugadores.InsertarJugador(new Jugador("Mendy", 5, "Defensa", 87, 82, 84, 70, 76));
			madrid.ArbolJugadores.InsertarJugador(new Jugador("Camavinga", 6, "Mediocampista", 88, 76, 86, 79, 85));
			madrid.ArbolJugadores.InsertarJugador(new Jugador("Bellingham", 7, "Mediocampista", 90, 78, 88, 86, 92));
			madrid.ArbolJugadores.InsertarJugador(new Jugador("Valverde", 8, "Mediocampista", 91, 80, 94, 83, 87));
			madrid.ArbolJugadores.InsertarJugador(new Jugador("Mbappe", 9, "Delantero", 99, 75, 90, 97, 84));
			madrid.ArbolJugadores.InsertarJugador(new Jugador("Vinicius", 10, "Delantero", 98, 74, 88, 94, 86));
			madrid.ArbolJugadores.InsertarJugador(new Jugador("Rodrygo", 11, "Delantero", 91, 70, 84, 88, 86));
			lista.AgregarEquipo(madrid);

			Equipo barcelona = new Equipo("Barcelona", "A", "España");
			barcelona.ArbolJugadores.InsertarJugador(new Jugador("Ter Stegen", 1, "Arquero", 48, 89, 90, 38, 74));
			barcelona.ArbolJugadores.InsertarJugador(new Jugador("Kounde", 2, "Defensa", 84, 76, 85, 72, 78));
			barcelona.ArbolJugadores.InsertarJugador(new Jugador("Araujo", 3, "Defensa", 83, 87, 91, 68, 74));
			barcelona.ArbolJugadores.InsertarJugador(new Jugador("Christensen", 4, "Defensa", 78, 82, 84, 66, 79));
			barcelona.ArbolJugadores.InsertarJugador(new Jugador("Balde", 5, "Defensa", 92, 69, 81, 70, 84));
			barcelona.ArbolJugadores.InsertarJugador(new Jugador("Pedri", 6, "Mediocampista", 88, 70, 84, 80, 96));
			barcelona.ArbolJugadores.InsertarJugador(new Jugador("Gavi", 7, "Mediocampista", 85, 72, 89, 77, 88));
			barcelona.ArbolJugadores.InsertarJugador(new Jugador("De Jong", 8, "Mediocampista", 86, 74, 87, 79, 91));
			barcelona.ArbolJugadores.InsertarJugador(new Jugador("Lewandowski", 9, "Delantero", 81, 81, 85, 94, 79));
			barcelona.ArbolJugadores.InsertarJugador(new Jugador("Ansu Fati", 10, "Delantero", 89, 72, 80, 88, 81));
			barcelona.ArbolJugadores.InsertarJugador(new Jugador("Yamal", 11, "Delantero", 93, 68, 82, 86, 90));
			lista.AgregarEquipo(barcelona);

			Equipo city = new Equipo("Manchester City", "A", "Inglaterra");
			city.ArbolJugadores.InsertarJugador(new Jugador("Ederson", 1, "Arquero", 55, 86, 88, 44, 85));
			city.ArbolJugadores.InsertarJugador(new Jugador("Walker", 2, "Defensa", 93, 78, 84, 72, 80));
			city.ArbolJugadores.InsertarJugador(new Jugador("Dias", 3, "Defensa", 79, 82, 92, 70, 75));
			city.ArbolJugadores.InsertarJugador(new Jugador("Akanji", 4, "Defensa", 81, 84, 88, 68, 73));
			city.ArbolJugadores.InsertarJugador(new Jugador("Gvardiol", 5, "Defensa", 84, 80, 86, 71, 79));
			city.ArbolJugadores.InsertarJugador(new Jugador("Rodri", 6, "Mediocampista", 82, 83, 95, 86, 92));
			city.ArbolJugadores.InsertarJugador(new Jugador("Bernardo Silva", 7, "Mediocampista", 88, 71, 87, 84, 93));
			city.ArbolJugadores.InsertarJugador(new Jugador("De Bruyne", 8, "Mediocampista", 86, 74, 90, 92, 99));
			city.ArbolJugadores.InsertarJugador(new Jugador("Julian Alvarez", 9, "Delantero", 89, 74, 86, 90, 82));
			city.ArbolJugadores.InsertarJugador(new Jugador("Haaland", 10, "Delantero", 95, 88, 90, 98, 76));
			city.ArbolJugadores.InsertarJugador(new Jugador("Foden", 11, "Delantero", 91, 69, 84, 87, 89));
			lista.AgregarEquipo(city);

			Equipo atletico = new Equipo("Atlético Madrid", "A", "España");
			atletico.ArbolJugadores.InsertarJugador(new Jugador("Oblak", 1, "Arquero", 45, 88, 91, 35, 68));
			atletico.ArbolJugadores.InsertarJugador(new Jugador("Molina", 2, "Defensa", 84, 76, 83, 70, 78));
			atletico.ArbolJugadores.InsertarJugador(new Jugador("Giménez", 3, "Defensa", 80, 85, 88, 65, 72));
			atletico.ArbolJugadores.InsertarJugador(new Jugador("Savic", 4, "Defensa", 76, 87, 86, 62, 70));
			atletico.ArbolJugadores.InsertarJugador(new Jugador("Reinildo", 5, "Defensa", 88, 79, 84, 68, 74));
			atletico.ArbolJugadores.InsertarJugador(new Jugador("Koke", 6, "Mediocampista", 79, 78, 88, 76, 88));
			atletico.ArbolJugadores.InsertarJugador(new Jugador("De Paul", 7, "Mediocampista", 82, 76, 85, 80, 86));
			atletico.ArbolJugadores.InsertarJugador(new Jugador("Llorente", 8, "Mediocampista", 89, 79, 89, 82, 84));
			atletico.ArbolJugadores.InsertarJugador(new Jugador("Griezmann", 9, "Delantero", 86, 73, 85, 90, 88));
			atletico.ArbolJugadores.InsertarJugador(new Jugador("Morata", 10, "Delantero", 84, 80, 83, 85, 76));
			atletico.ArbolJugadores.InsertarJugador(new Jugador("Correa", 11, "Delantero", 87, 72, 81, 82, 80));
			lista.AgregarEquipo(atletico);

			Equipo juventus = new Equipo("Juventus", "B", "Italia");
			juventus.ArbolJugadores.InsertarJugador(new Jugador("Szczesny", 1, "Arquero", 48, 90, 88, 35, 65));
			juventus.ArbolJugadores.InsertarJugador(new Jugador("Danilo", 2, "Defensa", 79, 80, 84, 68, 76));
			juventus.ArbolJugadores.InsertarJugador(new Jugador("Bremer", 3, "Defensa", 78, 86, 89, 64, 70));
			juventus.ArbolJugadores.InsertarJugador(new Jugador("Sandro", 4, "Defensa", 82, 81, 85, 66, 77));
			juventus.ArbolJugadores.InsertarJugador(new Jugador("Gatti", 5, "Defensa", 76, 85, 86, 60, 68));
			juventus.ArbolJugadores.InsertarJugador(new Jugador("Locatelli", 6, "Mediocampista", 80, 78, 87, 76, 84));
			juventus.ArbolJugadores.InsertarJugador(new Jugador("Chiesa", 7, "Mediocampista", 92, 74, 82, 85, 81));
			juventus.ArbolJugadores.InsertarJugador(new Jugador("Rabiot", 8, "Mediocampista", 83, 82, 88, 78, 82));
			juventus.ArbolJugadores.InsertarJugador(new Jugador("Vlahovic", 9, "Delantero", 84, 85, 83, 89, 72));
			juventus.ArbolJugadores.InsertarJugador(new Jugador("Di Maria", 10, "Delantero", 86, 72, 79, 88, 90));
			juventus.ArbolJugadores.InsertarJugador(new Jugador("Milik", 11, "Delantero", 80, 83, 81, 86, 74));
			lista.AgregarEquipo(juventus);

			Equipo inter = new Equipo("Inter de Milán", "B", "Italia");
			inter.ArbolJugadores.InsertarJugador(new Jugador("Onana", 1, "Arquero", 52, 88, 86, 40, 72));
			inter.ArbolJugadores.InsertarJugador(new Jugador("Skriniar", 2, "Defensa", 78, 86, 88, 62, 74));
			inter.ArbolJugadores.InsertarJugador(new Jugador("Bastoni", 3, "Defensa", 79, 80, 84, 68, 80));
			inter.ArbolJugadores.InsertarJugador(new Jugador("Dumfries", 4, "Defensa", 88, 79, 85, 72, 78));
			inter.ArbolJugadores.InsertarJugador(new Jugador("Dimarco", 5, "Defensa", 86, 74, 82, 74, 84));
			inter.ArbolJugadores.InsertarJugador(new Jugador("Barella", 6, "Mediocampista", 87, 73, 89, 82, 88));
			inter.ArbolJugadores.InsertarJugador(new Jugador("Brozovic", 7, "Mediocampista", 80, 77, 91, 77, 86));
			inter.ArbolJugadores.InsertarJugador(new Jugador("Calhanoglu", 8, "Mediocampista", 82, 75, 85, 84, 90));
			inter.ArbolJugadores.InsertarJugador(new Jugador("Lautaro", 9, "Delantero", 89, 78, 86, 91, 80));
			inter.ArbolJugadores.InsertarJugador(new Jugador("Lukaku", 10, "Delantero", 87, 94, 82, 88, 74));
			inter.ArbolJugadores.InsertarJugador(new Jugador("Dzeko", 11, "Delantero", 76, 83, 80, 85, 78));
			lista.AgregarEquipo(inter);

			Equipo chelsea = new Equipo("Chelsea", "B", "Inglaterra");
			chelsea.ArbolJugadores.InsertarJugador(new Jugador("Kepa", 1, "Arquero", 50, 84, 83, 38, 68));
			chelsea.ArbolJugadores.InsertarJugador(new Jugador("James", 2, "Defensa", 88, 82, 86, 78, 84));
			chelsea.ArbolJugadores.InsertarJugador(new Jugador("Silva", 3, "Defensa", 72, 78, 90, 64, 80));
			chelsea.ArbolJugadores.InsertarJugador(new Jugador("Chilwell", 4, "Defensa", 86, 76, 84, 72, 82));
			chelsea.ArbolJugadores.InsertarJugador(new Jugador("Koulibaly", 5, "Defensa", 79, 89, 88, 66, 74));
			chelsea.ArbolJugadores.InsertarJugador(new Jugador("Fernandez", 6, "Mediocampista", 81, 74, 87, 80, 91));
			chelsea.ArbolJugadores.InsertarJugador(new Jugador("Kante", 7, "Mediocampista", 90, 70, 92, 72, 82));
			chelsea.ArbolJugadores.InsertarJugador(new Jugador("Mount", 8, "Mediocampista", 84, 72, 84, 82, 86));
			chelsea.ArbolJugadores.InsertarJugador(new Jugador("Havertz", 9, "Delantero", 85, 76, 83, 86, 84));
			chelsea.ArbolJugadores.InsertarJugador(new Jugador("Sterling", 10, "Delantero", 91, 73, 82, 84, 80));
			chelsea.ArbolJugadores.InsertarJugador(new Jugador("Pulisic", 11, "Delantero", 88, 70, 80, 82, 78));
			lista.AgregarEquipo(chelsea);

			Equipo dortmund = new Equipo("Borussia Dortmund", "B", "Alemania");
			dortmund.ArbolJugadores.InsertarJugador(new Jugador("Kobel", 1, "Arquero", 51, 87, 85, 39, 70));
			dortmund.ArbolJugadores.InsertarJugador(new Jugador("Sule", 2, "Defensa", 80, 88, 86, 68, 76));
			dortmund.ArbolJugadores.InsertarJugador(new Jugador("Schlotterbeck", 3, "Defensa", 82, 83, 87, 66, 75));
			dortmund.ArbolJugadores.InsertarJugador(new Jugador("Guerreiro", 4, "Defensa", 85, 72, 82, 74, 86));
			dortmund.ArbolJugadores.InsertarJugador(new Jugador("Meunier", 5, "Defensa", 84, 79, 83, 70, 80));
			dortmund.ArbolJugadores.InsertarJugador(new Jugador("Bellingham", 6, "Mediocampista", 88, 78, 89, 85, 91));
			dortmund.ArbolJugadores.InsertarJugador(new Jugador("Reus", 7, "Mediocampista", 83, 72, 82, 88, 89));
			dortmund.ArbolJugadores.InsertarJugador(new Jugador("Brandt", 8, "Mediocampista", 82, 74, 84, 83, 88));
			dortmund.ArbolJugadores.InsertarJugador(new Jugador("Haller", 9, "Delantero", 78, 86, 83, 88, 74));
			dortmund.ArbolJugadores.InsertarJugador(new Jugador("Adeyemi", 10, "Delantero", 94, 71, 82, 84, 78));
			dortmund.ArbolJugadores.InsertarJugador(new Jugador("Malen", 11, "Delantero", 89, 73, 81, 85, 79));
			lista.AgregarEquipo(dortmund);

			Equipo psg = new Equipo("Paris Saint-Germain", "C", "Francia");
			psg.ArbolJugadores.InsertarJugador(new Jugador("Donnarumma", 1, "Arquero", 47, 92, 87, 39, 65));
			psg.ArbolJugadores.InsertarJugador(new Jugador("Hakimi", 2, "Defensa", 94, 73, 85, 78, 84));
			psg.ArbolJugadores.InsertarJugador(new Jugador("Marquinhos", 3, "Defensa", 79, 81, 88, 70, 78));
			psg.ArbolJugadores.InsertarJugador(new Jugador("Ramos", 4, "Defensa", 73, 86, 87, 76, 75));
			psg.ArbolJugadores.InsertarJugador(new Jugador("Nuno Mendes", 5, "Defensa", 91, 71, 83, 72, 82));
			psg.ArbolJugadores.InsertarJugador(new Jugador("Verratti", 6, "Mediocampista", 81, 68, 86, 78, 94));
			psg.ArbolJugadores.InsertarJugador(new Jugador("Ugarte", 7, "Mediocampista", 79, 76, 88, 70, 80));
			psg.ArbolJugadores.InsertarJugador(new Jugador("Vitinha", 8, "Mediocampista", 83, 70, 84, 80, 88));
			psg.ArbolJugadores.InsertarJugador(new Jugador("Mbappe", 9, "Delantero", 99, 75, 90, 97, 84));
			psg.ArbolJugadores.InsertarJugador(new Jugador("Neymar", 10, "Delantero", 91, 72, 82, 88, 92));
			psg.ArbolJugadores.InsertarJugador(new Jugador("Messi", 11, "Delantero", 85, 72, 78, 90, 98));
			lista.AgregarEquipo(psg);

			Equipo bayern = new Equipo("Bayern Munich", "C", "Alemania");
			bayern.ArbolJugadores.InsertarJugador(new Jugador("Neuer", 1, "Arquero", 52, 90, 89, 42, 77));
			bayern.ArbolJugadores.InsertarJugador(new Jugador("Mazraoui", 2, "Defensa", 84, 75, 84, 72, 80));
			bayern.ArbolJugadores.InsertarJugador(new Jugador("De Ligt", 3, "Defensa", 78, 87, 89, 68, 76));
			bayern.ArbolJugadores.InsertarJugador(new Jugador("Upamecano", 4, "Defensa", 83, 86, 87, 65, 72));
			bayern.ArbolJugadores.InsertarJugador(new Jugador("Davies", 5, "Defensa", 96, 74, 85, 70, 82));
			bayern.ArbolJugadores.InsertarJugador(new Jugador("Kimmich", 6, "Mediocampista", 83, 76, 90, 82, 91));
			bayern.ArbolJugadores.InsertarJugador(new Jugador("Goretzka", 7, "Mediocampista", 84, 85, 88, 84, 82));
			bayern.ArbolJugadores.InsertarJugador(new Jugador("Musiala", 8, "Mediocampista", 90, 70, 84, 86, 89));
			bayern.ArbolJugadores.InsertarJugador(new Jugador("Kane", 9, "Delantero", 83, 84, 86, 96, 88));
			bayern.ArbolJugadores.InsertarJugador(new Jugador("Sane", 10, "Delantero", 92, 74, 83, 86, 84));
			bayern.ArbolJugadores.InsertarJugador(new Jugador("Coman", 11, "Delantero", 94, 73, 82, 84, 83));
			lista.AgregarEquipo(bayern);

			Equipo arsenal = new Equipo("Arsenal", "C", "Inglaterra");
			arsenal.ArbolJugadores.InsertarJugador(new Jugador("Ramsdale", 1, "Arquero", 49, 86, 85, 37, 70));
			arsenal.ArbolJugadores.InsertarJugador(new Jugador("White", 2, "Defensa", 80, 77, 84, 70, 80));
			arsenal.ArbolJugadores.InsertarJugador(new Jugador("Saliba", 3, "Defensa", 81, 82, 86, 66, 76));
			arsenal.ArbolJugadores.InsertarJugador(new Jugador("Gabriel", 4, "Defensa", 79, 85, 87, 68, 74));
			arsenal.ArbolJugadores.InsertarJugador(new Jugador("Zinchenko", 5, "Defensa", 86, 73, 83, 74, 86));
			arsenal.ArbolJugadores.InsertarJugador(new Jugador("Odegaard", 6, "Mediocampista", 85, 73, 84, 86, 93));
			arsenal.ArbolJugadores.InsertarJugador(new Jugador("Rice", 7, "Mediocampista", 82, 82, 90, 78, 86));
			arsenal.ArbolJugadores.InsertarJugador(new Jugador("Havertz", 8, "Mediocampista", 85, 76, 83, 86, 84));
			arsenal.ArbolJugadores.InsertarJugador(new Jugador("Saka", 9, "Delantero", 92, 72, 86, 87, 85));
			arsenal.ArbolJugadores.InsertarJugador(new Jugador("Martinelli", 10, "Delantero", 93, 70, 84, 84, 80));
			arsenal.ArbolJugadores.InsertarJugador(new Jugador("Jesus", 11, "Delantero", 88, 75, 85, 88, 82));
			lista.AgregarEquipo(arsenal);

			Equipo tottenham = new Equipo("Tottenham", "C", "Inglaterra");
			tottenham.ArbolJugadores.InsertarJugador(new Jugador("Lloris", 1, "Arquero", 46, 84, 86, 36, 72));
			tottenham.ArbolJugadores.InsertarJugador(new Jugador("Romero", 2, "Defensa", 80, 83, 87, 68, 74));
			tottenham.ArbolJugadores.InsertarJugador(new Jugador("Dier", 3, "Defensa", 74, 84, 86, 64, 72));
			tottenham.ArbolJugadores.InsertarJugador(new Jugador("Van de Ven", 4, "Defensa", 92, 78, 85, 66, 75));
			tottenham.ArbolJugadores.InsertarJugador(new Jugador("Porro", 5, "Defensa", 87, 75, 83, 76, 84));
			tottenham.ArbolJugadores.InsertarJugador(new Jugador("Maddison", 6, "Mediocampista", 86, 72, 85, 86, 92));
			tottenham.ArbolJugadores.InsertarJugador(new Jugador("Bentancur", 7, "Mediocampista", 78, 79, 87, 76, 84));
			tottenham.ArbolJugadores.InsertarJugador(new Jugador("Kulusevski", 8, "Mediocampista", 84, 75, 85, 82, 86));
			tottenham.ArbolJugadores.InsertarJugador(new Jugador("Son", 9, "Delantero", 92, 72, 84, 89, 86));
			tottenham.ArbolJugadores.InsertarJugador(new Jugador("Richarlison", 10, "Delantero", 86, 77, 85, 84, 78));
			tottenham.ArbolJugadores.InsertarJugador(new Jugador("Johnson", 11, "Delantero", 90, 71, 82, 82, 80));
			lista.AgregarEquipo(tottenham);

			Equipo milan = new Equipo("AC Milan", "D", "Italia");
			milan.ArbolJugadores.InsertarJugador(new Jugador("Maignan", 1, "Arquero", 53, 87, 88, 43, 70));
			milan.ArbolJugadores.InsertarJugador(new Jugador("Calabria", 2, "Defensa", 81, 75, 84, 72, 80));
			milan.ArbolJugadores.InsertarJugador(new Jugador("Tomori", 3, "Defensa", 87, 78, 85, 68, 74));
			milan.ArbolJugadores.InsertarJugador(new Jugador("Thiaw", 4, "Defensa", 80, 82, 86, 66, 72));
			milan.ArbolJugadores.InsertarJugador(new Jugador("Theo", 5, "Defensa", 95, 78, 87, 76, 84));
			milan.ArbolJugadores.InsertarJugador(new Jugador("Bennacer", 6, "Mediocampista", 83, 70, 85, 78, 88));
			milan.ArbolJugadores.InsertarJugador(new Jugador("Tonali", 7, "Mediocampista", 82, 73, 88, 76, 86));
			milan.ArbolJugadores.InsertarJugador(new Jugador("Loftus-Cheek", 8, "Mediocampista", 84, 84, 86, 78, 80));
			milan.ArbolJugadores.InsertarJugador(new Jugador("Leao", 9, "Delantero", 96, 74, 85, 86, 82));
			milan.ArbolJugadores.InsertarJugador(new Jugador("Giroud", 10, "Delantero", 76, 85, 83, 90, 78));
			milan.ArbolJugadores.InsertarJugador(new Jugador("Pulisic", 11, "Delantero", 88, 70, 80, 82, 84));
			lista.AgregarEquipo(milan);

			Equipo sevilla = new Equipo("Sevilla", "D", "España");
			sevilla.ArbolJugadores.InsertarJugador(new Jugador("Bono", 1, "Arquero", 49, 85, 87, 35, 66));
			sevilla.ArbolJugadores.InsertarJugador(new Jugador("Navas", 2, "Defensa", 82, 73, 83, 72, 84));
			sevilla.ArbolJugadores.InsertarJugador(new Jugador("Ramos", 3, "Defensa", 73, 86, 87, 76, 75));
			sevilla.ArbolJugadores.InsertarJugador(new Jugador("Bade", 4, "Defensa", 78, 84, 86, 64, 70));
			sevilla.ArbolJugadores.InsertarJugador(new Jugador("Acuna", 5, "Defensa", 85, 76, 84, 74, 82));
			sevilla.ArbolJugadores.InsertarJugador(new Jugador("Jordan", 6, "Mediocampista", 78, 75, 84, 76, 85));
			sevilla.ArbolJugadores.InsertarJugador(new Jugador("Rakitic", 7, "Mediocampista", 74, 78, 85, 82, 89));
			sevilla.ArbolJugadores.InsertarJugador(new Jugador("Ocampos", 8, "Mediocampista", 86, 78, 83, 82, 80));
			sevilla.ArbolJugadores.InsertarJugador(new Jugador("En-Nesyri", 9, "Delantero", 86, 79, 82, 84, 72));
			sevilla.ArbolJugadores.InsertarJugador(new Jugador("Lamela", 10, "Delantero", 82, 74, 80, 84, 82));
			sevilla.ArbolJugadores.InsertarJugador(new Jugador("Suso", 11, "Delantero", 80, 72, 79, 82, 86));
			lista.AgregarEquipo(sevilla);

			Equipo porto = new Equipo("Porto", "D", "Portugal");
			porto.ArbolJugadores.InsertarJugador(new Jugador("Costa", 1, "Arquero", 54, 86, 87, 41, 68));
			porto.ArbolJugadores.InsertarJugador(new Jugador("Mario", 2, "Defensa", 83, 75, 84, 72, 80));
			porto.ArbolJugadores.InsertarJugador(new Jugador("Pepe", 3, "Defensa", 74, 80, 88, 68, 74));
			porto.ArbolJugadores.InsertarJugador(new Jugador("Cardoso", 4, "Defensa", 79, 83, 85, 66, 72));
			porto.ArbolJugadores.InsertarJugador(new Jugador("Wendell", 5, "Defensa", 82, 76, 83, 70, 78));
			porto.ArbolJugadores.InsertarJugador(new Jugador("Eustaquio", 6, "Mediocampista", 80, 72, 85, 76, 86));
			porto.ArbolJugadores.InsertarJugador(new Jugador("Varela", 7, "Mediocampista", 78, 74, 86, 74, 82));
			porto.ArbolJugadores.InsertarJugador(new Jugador("Galeno", 8, "Mediocampista", 90, 73, 84, 80, 83));
			porto.ArbolJugadores.InsertarJugador(new Jugador("Taremi", 9, "Delantero", 85, 78, 84, 88, 82));
			porto.ArbolJugadores.InsertarJugador(new Jugador("Martinez", 10, "Delantero", 87, 74, 83, 86, 78));
			porto.ArbolJugadores.InsertarJugador(new Jugador("Conceicao", 11, "Delantero", 89, 70, 82, 82, 80));
			lista.AgregarEquipo(porto);

			Equipo ajax = new Equipo("Ajax", "D", "Holanda");
			ajax.ArbolJugadores.InsertarJugador(new Jugador("Rulli", 1, "Arquero", 48, 86, 85, 37, 68));
			ajax.ArbolJugadores.InsertarJugador(new Jugador("Rensch", 2, "Defensa", 82, 74, 83, 70, 78));
			ajax.ArbolJugadores.InsertarJugador(new Jugador("Timber", 3, "Defensa", 84, 75, 85, 68, 80));
			ajax.ArbolJugadores.InsertarJugador(new Jugador("Bassey", 4, "Defensa", 81, 84, 86, 66, 72));
			ajax.ArbolJugadores.InsertarJugador(new Jugador("Wijndal", 5, "Defensa", 83, 73, 84, 70, 80));
			ajax.ArbolJugadores.InsertarJugador(new Jugador("Alvarez", 6, "Mediocampista", 78, 80, 86, 72, 78));
			ajax.ArbolJugadores.InsertarJugador(new Jugador("Berghuis", 7, "Mediocampista", 82, 76, 84, 84, 88));
			ajax.ArbolJugadores.InsertarJugador(new Jugador("Taylor", 8, "Mediocampista", 80, 72, 83, 78, 84));
			ajax.ArbolJugadores.InsertarJugador(new Jugador("Kudus", 9, "Delantero", 88, 74, 84, 86, 82));
			ajax.ArbolJugadores.InsertarJugador(new Jugador("Brobbey", 10, "Delantero", 84, 83, 82, 84, 76));
			ajax.ArbolJugadores.InsertarJugador(new Jugador("Tadic", 11, "Delantero", 79, 74, 82, 86, 90));
			lista.AgregarEquipo(ajax);


			return lista;
		}
	}
}
	
