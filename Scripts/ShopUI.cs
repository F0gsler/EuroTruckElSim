using Godot;

<<<<<<< HEAD
// =====================================================================
// ShopUI = shoppen, hvor man køber nye lastbiler.
//
// Scriptet sidder på noden "Shop" (i scenen Shop.tscn), som ligger i main.tscn.
// Det gør følgende:
//   - Laver én knap for hver lastbil i mappen "Items".
//   - Viser og skjuler shoppen, når man trykker E ved det lilla SHOP-felt.
//   - Lukker shoppen, hvis man kører væk.
//   - Trækker penge fra pungen og skifter lastbil, når man køber.
//
// "VBoxContainer" er en Godot-node, der stiller sine børn (her knapperne)
// under hinanden i en lodret liste.
// =====================================================================
public partial class ShopUI : VBoxContainer
{
	// Lastbilen, som shoppen skal sælge til. Den er sat i main.tscn.
	[Export] public Truck Truck;

	// Det lilla SHOP-felt ude i verden. Bruges til at se, om lastbilen holder ved shoppen.
	[Export] public Node2D ShopStop;

	// Den lille besked-boks, der popper op, når man har købt noget
	// (fx "Du købte ..." eller "Du har ikke råd til ...").
	private AcceptDialog _popup = new AcceptDialog();

	// _Ready kører ÉN gang, når spillet starter.
	public override void _Ready()
	{
		// Shoppen er skjult fra start. Den kommer først frem, når man trykker E ved shoppen.
		Visible = false;

		// Gør besked-boksen klar.
		_popup.Title = "Shop";
		AddChild(_popup);

		// Gå igennem alle filerne i mappen "Items". Hver fil er én lastbil.
=======
// Shoppen hvor man køber nye lastbiler
public partial class ShopUI : VBoxContainer
{
	[Export] public Truck Truck;        // Lastbilen
	[Export] public Node2D ShopStop;    // Hvor shoppen ligger

	// Pop-up vindue til beskeder
	private AcceptDialog _popup = new AcceptDialog();

	// Kører en gang når spillet starter
	public override void _Ready()
	{
		Visible = false; // Shoppen er skjult fra start
		_popup.Title = "Shop";
		AddChild(_popup);

		// Lav en knap for hver lastbil i mappen "Items"
>>>>>>> e255fff2bc2c316fcba5a11a4e9361d4312f6dea
		foreach (string file in DirAccess.GetFilesAt("res://Items"))
		{
			// Indlæs lastbilen fra filen.
			// (Når spillet er eksporteret, hedder filerne ".tres.remap",
			// derfor fjerner vi ".remap" fra navnet.)
			var item = GD.Load<TruckHandling>("res://Items/" + file.Replace(".remap", ""));

			// Lav en knap med lastbilens navn, pris, fart og antal kasser.
			var button = new Button();
			button.Text = item.Name + " - " + item.Price + " kr (fart " + item.Speed + ", cargo " + item.Cargo + " kasser)";
<<<<<<< HEAD

			// Når man klikker på knappen, skal Buy køres med netop denne lastbil.
			button.Pressed += () => Buy(item);

			// Sæt knappen ind i shoppen, så den bliver vist.
=======
			button.Pressed += () => Buy(item); // Køb når man klikker
>>>>>>> e255fff2bc2c316fcba5a11a4e9361d4312f6dea
			AddChild(button);
		}
	}

	// Er lastbilen ved shoppen?
	// Svarer true, hvis lastbilen er mindre end 150 pixels fra shoppen (vandret).
	private bool AtShop()
	{
		// Mathf.Abs fjerner minus, så det er ligegyldigt om lastbilen er til venstre eller højre.
		return Mathf.Abs(Truck.GlobalPosition.X - ShopStop.GlobalPosition.X) < 150;
	}

<<<<<<< HEAD
	// Kaldes af Godot, når der trykkes på en tast, som ingen andre har brugt.
=======
	// Tryk E ved shoppen for at åbne eller lukke den
>>>>>>> e255fff2bc2c316fcba5a11a4e9361d4312f6dea
	public override void _UnhandledKeyInput(InputEvent @event)
	{
		// Reager kun hvis:
		//   - det er en tast (InputEventKey)
		//   - den bliver trykket NED (ikke sluppet)
		//   - det ikke er en gentagelse, fordi tasten holdes nede (Echo)
		//   - tasten er E
		//   - lastbilen holder ved shoppen
		if (@event is InputEventKey key && key.Pressed && !key.Echo && key.PhysicalKeycode == Key.E && AtShop())
		{
			// Skift mellem vist og skjult (! betyder "det modsatte af").
			Visible = !Visible;

			// Fortæl Godot, at vi har brugt E-trykket, så missionerne ikke også
			// reagerer på det.
			GetViewport().SetInputAsHandled();
		}
	}

	// _Process kører hver eneste frame (mange gange i sekundet).
	public override void _Process(double delta)
	{
		// Luk shoppen når man kører væk
		if (Visible && !AtShop())
		{
			Visible = false;
		}
	}

<<<<<<< HEAD
	// Kaldes når man klikker på en lastbil-knap i shoppen.
=======
	// Prøv at købe en lastbil
>>>>>>> e255fff2bc2c316fcba5a11a4e9361d4312f6dea
	private void Buy(TruckHandling item)
	{
		if (Truck.Handling == item)
		{
<<<<<<< HEAD
			// Man kører allerede i den lastbil, så der sker ingenting.
=======
			// Har den allerede
>>>>>>> e255fff2bc2c316fcba5a11a4e9361d4312f6dea
			_popup.DialogText = "Du kører allerede i " + item.Name;
		}
		else if (Truck.Money < item.Price)
		{
<<<<<<< HEAD
			// Der er ikke penge nok i pungen.
=======
			// Ikke penge nok
>>>>>>> e255fff2bc2c316fcba5a11a4e9361d4312f6dea
			_popup.DialogText = "Du har ikke råd til " + item.Name;
		}
		else
		{
<<<<<<< HEAD
			// Køb lastbilen: træk prisen fra pungen og skift lastbil.
			Truck.Money -= item.Price; // -= betyder "træk fra"
=======
			// Betal og skift lastbil
			Truck.Money -= item.Price;
>>>>>>> e255fff2bc2c316fcba5a11a4e9361d4312f6dea
			Truck.SetHandling(item);
			_popup.DialogText = "Du købte " + item.Name + "\nPenge tilbage: " + Truck.Money + " kr";
		}

<<<<<<< HEAD
		// Vis besked-boksen midt på skærmen.
		_popup.PopupCentered();
=======
		_popup.PopupCentered(); // Vis beskeden
>>>>>>> e255fff2bc2c316fcba5a11a4e9361d4312f6dea
	}
}
