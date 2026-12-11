using Godot;

// En lastbil-model med navn, pris, billede, fart og cargo.
// Filen gemmer kun data. Den gør ikke noget selv.
//
// Sådan tilføjer du en ny lastbil til shoppen:
// 1. Højreklik på mappen "Items" i FileSystem
// 2. Vælg Create New -> Resource... -> TruckHandling
// 3. Gem filen i "Items"
// 4. Udfyld navn, pris, billede, fart og cargo i Inspectoren
[GlobalClass]
public partial class TruckHandling : Resource
{
	// [Export] gør at man kan ændre værdien i Inspectoren
	[Export] public string Name = "";        // Navn i shoppen
	[Export] public int Price;               // Pris i kr
	[Export] public int co2;                 // CO2 (bruges ikke endnu)
	[Export] public Texture2D Image;         // Billede af lastbilen
	[Export] public float Speed = 400f;      // Fart
	[Export] public int Cargo = 1; // Hvor mange kasser lastbilen kan bære
}
