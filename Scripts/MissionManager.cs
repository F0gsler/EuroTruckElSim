using Godot;

<<<<<<< HEAD
// =====================================================================
// MissionManager = det der får missionerne til at virke i spillet.
//
// Scriptet sidder på noden "Missions" i main.tscn. Under den ligger tre
// Marker2D-noder: "Pickup", "Delivery" og "Charger". Det er de tre stop,
// man skal køre hen til.
//
// Reglerne (hvor mange kasser, batteri, penge) står i MissionProgress.cs.
// Denne fil sørger for alt det, man SER og GØR i spillet:
//   - Skriver navnet over hvert stop (PICKUP, DELIVERY, CHARGER).
//   - Viser teksten øverst til venstre (pung, opgave, batteri osv.).
//   - Holder øje med, om man trykker E ved det rigtige stop.
//   - Lægger penge i pungen, når man afleverer.
// =====================================================================
public partial class MissionManager : Node2D
{
	// Reglerne for missionerne (se MissionProgress.cs).
	private readonly MissionProgress _missions = new();

	// De tre stop i verden (Pickup, Delivery, Charger). Et "array" ([])
	// er en liste med en fast længde. Her er der plads til 3 stop.
	private readonly Marker2D[] _stops = new Marker2D[StopNames.Length];

	// Navnet på hvert stop, i samme rækkefølge som trinnene i MissionProgress:
	//   0 = Pickup (varehuset), 1 = Delivery (huset), 2 = Charger (tankstationen).
	// Navnet skal være præcis det samme som nodens navn i main.tscn.
	private static readonly string[] StopNames = { "Pickup", "Delivery", "Charger" };

	// Ting vi skal bruge igen og igen. De bliver sat i _Ready nedenfor.
	private Truck _truck;                   // Lastbilen
	private CollisionShape2D _truckShape;   // Lastbilens "kasse". Bruges til at måle, hvor lastbilen er.
	private Label _status;                  // Teksten med opgave, kasser, batteri og ture
	private Label _money;                   // Teksten "Pung: X kr"
	private ProgressBar _battery;           // Batteri-bjælken
	private Polygon2D _cargo;               // Den gule kasse oven på lastbilen
	private bool _interactRequested;        // Bliver true, når man trykker E

	// _Ready kører ÉN gang, når spillet starter.
	public override void _Ready()
	{
		// Find lastbilen. "../Truck" betyder: gå ét trin op (til "main"),
		// og find så noden der hedder "Truck".
		_truck = GetNode<Truck>("../Truck");
		_truckShape = _truck.GetNode<CollisionShape2D>("CollisionShape2D");

		// Gå igennem de tre stop én ad gangen (i = 0, 1, 2).
=======
// Styrer missionen i spillet: felterne, HUD'en og E-tasten
public partial class MissionManager : Node2D
{
	private readonly MissionProgress _missions = new(); // Reglerne for missionen
	private readonly Marker2D[] _stops = new Marker2D[BayStyles.Length]; // De tre felter
	// Navn og farve på hvert felt
	private static readonly (string NodeName, Color Color)[] BayStyles =
	{
		("Pickup", Colors.Goldenrod),        // Gul: hent
		("Delivery", Colors.CornflowerBlue), // Blå: aflever
		("Charger", Colors.MediumSeaGreen)   // Grøn: lad op
	};
	private Truck _truck;
	private CollisionShape2D _truckShape;
	private Label _status;            // Tekst med opgave og info
	private Label _money;             // Tekst med penge
	private ProgressBar _battery;     // Batteribjælke
	private Polygon2D _cargo;         // Kassen på lastbilen
	private bool _interactRequested;  // Er E trykket?

	// Kører en gang når spillet starter
	public override void _Ready()
	{
		// Find lastbilen
		_truck = GetNode<Truck>("../Truck");
		_truckShape = _truck.GetNode<CollisionShape2D>("CollisionShape2D");

		// Find felterne og sæt et navn over dem
>>>>>>> e255fff2bc2c316fcba5a11a4e9361d4312f6dea
		for (int i = 0; i < _stops.Length; i++)
		{
			// Find stoppet i scenen ud fra navnet.
			_stops[i] = GetNode<Marker2D>(StopNames[i]);

			// Sæt en tekst over stoppet med dets navn med STORE bogstaver (fx "PICKUP").
			_stops[i].AddChild(new Label
			{
				Text = StopNames[i].ToUpperInvariant(),
				Position = new Vector2(-100, -230),   // Over stoppet
				Size = new Vector2(200, 30),
				HorizontalAlignment = HorizontalAlignment.Center
			});
		}
<<<<<<< HEAD

		// Lav den gule kasse, der vises oven på lastbilen, når man har last med.
		// Polygon er de fire hjørner af kassen. Den er skjult fra start.
=======
		// Lav en gul kasse på lastbilen (skjult fra start)
>>>>>>> e255fff2bc2c316fcba5a11a4e9361d4312f6dea
		_cargo = new Polygon2D
		{
			Polygon = new[] { new Vector2(-30, -164), new Vector2(30, -164), new Vector2(30, -104), new Vector2(-30, -104) },
			Color = Colors.Goldenrod, Visible = false
		};
		_truck.AddChild(_cargo); // Sæt kassen på lastbilen, så den kører med

		// Lav teksten og batteri-bjælken øverst til venstre.
		CreateHud();
	}

<<<<<<< HEAD
	// Laver "HUD'en" = de ting der altid står øverst til venstre på skærmen.
=======
	// Laver teksten og batteribjælken øverst på skærmen
>>>>>>> e255fff2bc2c316fcba5a11a4e9361d4312f6dea
	private void CreateHud()
	{
		// En CanvasLayer bliver liggende fast på skærmen, selv når kameraet flytter sig.
		var hud = new CanvasLayer();
		AddChild(hud);

		// En boks med baggrund, 16 pixels fra hjørnet.
		var panel = new PanelContainer { Position = new Vector2(16, 16) };
		hud.AddChild(panel);

		// En lodret liste, så tingene står under hinanden.
		var rows = new VBoxContainer();
		panel.AddChild(rows);

		// 1. linje: pungen med stor skrift.
		_money = new Label();
		_money.AddThemeFontSizeOverride("font_size", 28);
		rows.AddChild(_money);

		// 2. linje: hvilke taster man bruger.
		rows.AddChild(new Label { Text = "A/D eller pile: kør | E: hent / aflever / shop" });

		// 3. og 4. linje: opgaven og info om kasser, batteri og ture.
		_status = new Label();
		rows.AddChild(_status);

		// Batteri-bjælken (går fra 0 til 100).
		_battery = new ProgressBar { CustomMinimumSize = new Vector2(400, 24), MaxValue = 100 };
		rows.AddChild(_battery);

		// Skriv de første tekster med det samme.
		UpdateHud();
	}

<<<<<<< HEAD
	// Kaldes af Godot, når der trykkes på en tast, som ingen andre har brugt.
	// (Shoppen får E først, hvis man holder ved shoppen.)
=======
	// Husk når der trykkes E
>>>>>>> e255fff2bc2c316fcba5a11a4e9361d4312f6dea
	public override void _UnhandledKeyInput(InputEvent @event)
	{
		// Er det tasten E, der lige er blevet trykket ned?
		if (@event is InputEventKey key && key.Pressed && !key.Echo && key.PhysicalKeycode == Key.E)
		{
			// Husk at der er trykket E. Selve handlingen sker i _PhysicsProcess nedenfor.
			_interactRequested = true;

			// Fortæl Godot, at vi har brugt E-trykket.
			GetViewport().SetInputAsHandled();
		}
	}

<<<<<<< HEAD
	// _PhysicsProcess kører ca. 60 gange i sekundet.
	public override void _PhysicsProcess(double delta)
	{
		// Holder lastbilen stille? Det gør den, hvis den næsten ingen fart har,
		// OG spilleren ikke trykker på A/D lige nu.
		// (Vi tjekker også tasterne, så man ikke kan snyde ved at trykke E
		// i præcis samme øjeblik, som man begynder at køre.)
		bool parked = _truck.Velocity.LengthSquared() < 1f
			&& Mathf.IsZeroApprox(Input.GetAxis("move_left", "move_right"));

		// Har spilleren trykket E?
=======
	// Kører mange gange i sekundet
	public override void _PhysicsProcess(double delta)
	{
		// Holder lastbilen stille?
		// Input also prevents an interaction from racing a movement tick.
		bool parked = _truck.Velocity.LengthSquared() < 1f
			&& Mathf.IsZeroApprox(Input.GetAxis("move_left", "move_right"));
		// Hvis E er trykket: hent eller aflever ved det felt vi står ved
>>>>>>> e255fff2bc2c316fcba5a11a4e9361d4312f6dea
		if (_interactRequested)
		{
			// Tjek alle tre stop. Holder vi ved et af dem, så prøv at
			// hente/aflevere der. Interact giver penge tilbage, hvis vi
			// afleverede, og dem lægger vi i pungen.
			for (int i = 0; i < _stops.Length; i++)
			{
				if (AtStop(i))
					_truck.Money += _missions.Interact((MissionProgress.Stage)i, parked, _truck.Handling.Cargo);
			}
			// E-trykket er brugt, så vi nulstiller det.
			_interactRequested = false;
		}
<<<<<<< HEAD

		// Lad batteriet op, hvis vi holder stille ved laderen (tankstationen).
		_missions.TickCharge(delta, parked && AtStop((int)MissionProgress.Stage.Charge));

		// Vis kun den gule kasse, hvis vi har last med.
		_cargo.Visible = _missions.HasCargo;

		// Opdater teksten øverst.
		UpdateHud();
	}

	// Holder lastbilen i stop nummer "index"?
	// Svarer true, hvis lastbilens midte er højst 60 pixels fra stoppets midte
	// vandret, og højst 20 pixels lodret.
=======
		// Lad op ved opladeren
		_missions.TickCharge(delta, parked && AtStop((int)MissionProgress.Stage.Charge));
		_cargo.Visible = _missions.HasCargo; // Vis kassen hvis vi har last
		UpdateHud();
		QueueRedraw(); // Tegn felterne igen
	}

	// Står lastbilen i feltet?
	// Even the longest truck (600 px) fits in a 680x260 bay within these bounds.
>>>>>>> e255fff2bc2c316fcba5a11a4e9361d4312f6dea
	private bool AtStop(int index)
	{
		Vector2 offset = _truckShape.GlobalPosition - _stops[index].GlobalPosition;
		return Mathf.Abs(offset.X) <= 60 && Mathf.Abs(offset.Y) <= 20;
	}

<<<<<<< HEAD
	// Skriver alle teksterne øverst til venstre på ny.
=======
	// Opdater teksten på skærmen
>>>>>>> e255fff2bc2c316fcba5a11a4e9361d4312f6dea
	private void UpdateHud()
	{
		// Pungen.
		_money.Text = "Pung: " + _truck.Money + " kr";

<<<<<<< HEAD
		// Vælg opgave-teksten ud fra hvilket trin vi er på.
		// "switch" er en kort måde at skrive mange "if" på.
		// "_" betyder "alle andre", her trinnet Charge.
=======
		// Tekst for opgaven vi er i gang med
>>>>>>> e255fff2bc2c316fcba5a11a4e9361d4312f6dea
		string objective = _missions.Current switch
		{
			MissionProgress.Stage.Pickup => "1/3 Hent: parkér ved varehuset og tryk E.",
			MissionProgress.Stage.Delivery => "2/3 Aflever: parkér ved huset og tryk E.",
			_ => "3/3 Lad op: hold stille ved tankstationen til 80%."
		};
<<<<<<< HEAD

		// Fortæl spilleren, hvilken vej de skal køre for at nå det næste stop.
=======
		// Vis hvilken vej man skal køre
>>>>>>> e255fff2bc2c316fcba5a11a4e9361d4312f6dea
		string direction;
		int target = (int)_missions.Current; // Nummeret på det stop vi skal hen til
		float distance = _stops[target].GlobalPosition.X - _truckShape.GlobalPosition.X;
		if (AtStop(target))
			direction = " | Du er fremme";
		else
			// Er afstanden større end 0, ligger stoppet til højre, ellers til venstre.
			// "? :" betyder: hvis (betingelse) så det første, ellers det andet.
			direction = distance > 0 ? " | Kør HØJRE >>" : " | << Kør VENSTRE";

		// Sæt hele teksten sammen. "\n" betyder ny linje.
		_status.Text = objective + direction
			+ "\nLast: " + _missions.Crates + "/" + _truck.Handling.Cargo + " kasser"
			+ " (" + MissionProgress.PayPerCrate + " kr pr. kasse)"
			+ " | Batteri: " + Mathf.Round(_missions.BatteryPercent) + "%"
			+ " | Ture: " + _missions.Trips;

		// Opdater batteri-bjælken.
		_battery.Value = _missions.BatteryPercent;
	}
<<<<<<< HEAD
=======

	// Tegn de tre farvede felter
	public override void _Draw()
	{
		for (int i = 0; i < _stops.Length; i++)
		{
			if (_stops[i] == null) continue;
			var bay = new Rect2(_stops[i].Position - new Vector2(340, 150), new Vector2(680, 260));
			Color color = BayStyles[i].Color;
			DrawRect(bay, new Color(color, 0.18f));
			DrawRect(bay, color, false, (int)_missions.Current == i ? 5f : 2f); // Tyk kant = næste mål
		}
	}
>>>>>>> e255fff2bc2c316fcba5a11a4e9361d4312f6dea
}
