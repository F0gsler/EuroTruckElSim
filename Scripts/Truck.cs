using Godot;

<<<<<<< HEAD
// =====================================================================
// Truck = selve lastbilen, som spilleren styrer.
//
// Scriptet sidder på noden "Truck" i scenen truck.tscn.
// Det sørger for tre ting:
//   1. Lastbilen kører til venstre og højre, når man trykker A/D (eller pilene).
//   2. Billedet vender den vej, man kører.
//   3. Lastbilen holder styr på spillerens penge (pungen).
//
// "CharacterBody2D" er en Godot-node, der er lavet til ting, som
// spilleren styrer og som kan bevæge sig rundt.
// =====================================================================
public partial class Truck : CharacterBody2D
{
	// Hvilken lastbil vi kører i lige nu (et "datakort" fra mappen Items,
	// se TruckHandling.cs). Her står fart, billede, hvor mange kasser osv.
	[Export] public TruckHandling Handling;

	// Spillerens penge. Missionerne lægger penge i, og shoppen trækker penge ud.
	// Vil du starte med flere penge, kan du ændre tallet i Inspectoren.
	[Export] public int Money = 0; // Din pung

	// _Ready kører ÉN gang, lige når spillet starter og lastbilen er klar.
=======
// Lastbilen som spilleren styrer
public partial class Truck : CharacterBody2D
{
	[Export] public TruckHandling Handling; // Den lastbil-model vi kører i nu
	[Export] public int Money = 0; // Din pung

	// Kører en gang når spillet starter
>>>>>>> e255fff2bc2c316fcba5a11a4e9361d4312f6dea
	public override void _Ready()
	{
		// Sæt billedet osv. ud fra den lastbil, vi starter med.
		SetHandling(Handling);
	}

	// Skifter til en anden lastbil (bruges også af shoppen, når man køber en ny).
	public void SetHandling(TruckHandling handling)
	{
		// Husk den nye lastbil, så farten og antal kasser også skifter.
		Handling = handling;
<<<<<<< HEAD

		// Find barnet "Sprite2D" (den node der viser billedet) og giv den
		// den nye lastbils billede.
		GetNode<Sprite2D>("Sprite2D").Texture = handling.Image;
	}

	// _PhysicsProcess kører mange gange i sekundet (ca. 60 gange).
	// "delta" er hvor lang tid der er gået siden sidste gang (i sekunder).
	public override void _PhysicsProcess(double delta)
	{
		// Læs tasterne:
		//   -1 = venstre (A eller venstre pil)
		//    0 = ingen tast
		//    1 = højre (D eller højre pil)
		// Navnene "move_left" og "move_right" er sat op under
		// Project -> Project Settings -> Input Map.
=======
		GetNode<Sprite2D>("Sprite2D").Texture = handling.Image; // Skift billedet
	}

	// Kører mange gange i sekundet
	public override void _PhysicsProcess(double delta)
	{
		// -1 = venstre, 1 = højre, 0 = står stille
>>>>>>> e255fff2bc2c316fcba5a11a4e9361d4312f6dea
		float retning = Input.GetAxis("move_left", "move_right");

		// Vend billedet efter hvilken vej man kører.
		// FlipH = true spejler billedet, så lastbilen vender mod venstre.
		// Når man ikke trykker på noget (retning er 0), sker der ingenting,
		// så lastbilen bliver ved med at vende den vej, den sidst kørte.
		if (retning < 0)
		{
			GetNode<Sprite2D>("Sprite2D").FlipH = true;
		}
		else if (retning > 0)
		{
			GetNode<Sprite2D>("Sprite2D").FlipH = false;
		}

<<<<<<< HEAD
		// Velocity = hastighed og retning. X er vandret (venstre/højre),
		// Y er lodret. Y er 0, så lastbilen kun kører vandret.
=======
		// Flyt lastbilen
>>>>>>> e255fff2bc2c316fcba5a11a4e9361d4312f6dea
		Velocity = new Vector2(retning * Handling.Speed, 0);

		// MoveAndSlide flytter lastbilen ud fra Velocity.
		MoveAndSlide();
	}
}
