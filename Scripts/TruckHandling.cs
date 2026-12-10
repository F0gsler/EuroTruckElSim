// "using Godot;" giver os adgang til alle Godots ting (Resource, Texture2D osv.)
using Godot;

// =====================================================================
// TruckHandling = et "datakort" for én lastbil.
//
// Filen indeholder ingen logik, kun tal og et billede, der beskriver en
// lastbil: navn, pris, fart osv. Hver lastbil i shoppen er en .tres-fil
// i mappen "Items", som er lavet ud fra denne klasse.
//
// Sådan tilføjer du en ny lastbil til shoppen:
// 1. Højreklik på mappen "Items" i FileSystem
// 2. Vælg Create New -> Resource... -> TruckHandling
// 3. Gem filen i "Items"
// 4. Udfyld navn, pris, billede, fart og cargo i Inspectoren
// =====================================================================

// [GlobalClass] gør, at Godot kan finde "TruckHandling" i listen,
// når man vælger Create New -> Resource... i editoren.
[GlobalClass]
public partial class TruckHandling : Resource
{
	// [Export] betyder: "vis feltet i Inspectoren", så man kan ændre
	// værdien i Godot uden at røre koden.

	[Export] public string Name = "";       // Lastbilens navn, som vises i shoppen
	[Export] public int Price;               // Hvad lastbilen koster i shoppen (i kr)
	[Export] public int co2;                 // CO2-udslip (bliver ikke brugt i spillet endnu)
	[Export] public Texture2D Image;         // Billedet af lastbilen (en PNG fra mappen Sprites)
	[Export] public float Speed = 400f;      // Hvor hurtigt lastbilen kører (pixels pr. sekund)
	[Export] public int Cargo = 1;           // Hvor mange kasser lastbilen kan bære
}
