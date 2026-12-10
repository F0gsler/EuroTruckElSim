using Godot;

// =====================================================================
// MissionManager = det der får missionerne til at virke i spillet.
//
// Scriptet sidder på noden "Missions" i main.tscn. Under den ligger tre
// Marker2D-noder: "Pickup", "Delivery" og "Charger". Det er de tre felter,
// man skal køre hen til.
//
// Reglerne (hvor mange kasser, batteri, penge) står i MissionProgress.cs.
// Denne fil sørger for alt det, man SER og GØR i spillet:
//   - Tegner de farvede felter på vejen.
//   - Viser teksten øverst til venstre (pung, opgave, batteri osv.).
//   - Holder øje med, om man trykker E ved det rigtige felt.
//   - Lægger penge i pungen, når man afleverer.
// =====================================================================
public partial class MissionManager : Node2D
{
	// Reglerne for missionerne (se MissionProgress.cs).
	private readonly MissionProgress _missions = new();

	// De tre felter i verden (Pickup, Delivery, Charger). Et "array" ([])
	// er en liste med en fast længde. Her er der plads til 3 felter.
	private readonly Marker2D[] _stops = new Marker2D[BayStyles.Length];

	// Navn og farve for hvert felt, i samme rækkefølge som trinnene i MissionProgress:
	//   0 = Pickup (gul), 1 = Delivery (blå), 2 = Charger (grøn).
	// Navnet skal være præcis det samme som nodens navn i main.tscn.
	private static readonly (string NodeName, Color Color)[] BayStyles =
	{
		("Pickup", Colors.Goldenrod),
		("Delivery", Colors.CornflowerBlue),
		("Charger", Colors.MediumSeaGreen)
	};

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

		// Gå igennem de tre felter én ad gangen (i = 0, 1, 2).
		for (int i = 0; i < _stops.Length; i++)
		{
			// Find feltet i scenen ud fra navnet.
			_stops[i] = GetNode<Marker2D>(BayStyles[i].NodeName);

			// Sæt en tekst over feltet med dets navn med STORE bogstaver (fx "PICKUP").
			_stops[i].AddChild(new Label
			{
				Text = BayStyles[i].NodeName.ToUpperInvariant(),
				Position = new Vector2(-100, -230),   // Over feltet
				Size = new Vector2(200, 30),
				HorizontalAlignment = HorizontalAlignment.Center
			});
		}

		// Lav den gule kasse, der vises oven på lastbilen, når man har last med.
		// Polygon er de fire hjørner af kassen. Den er skjult fra start.
		_cargo = new Polygon2D
		{
			Polygon = new[] { new Vector2(-30, -164), new Vector2(30, -164), new Vector2(30, -104), new Vector2(-30, -104) },
			Color = Colors.Goldenrod, Visible = false
		};
		_truck.AddChild(_cargo); // Sæt kassen på lastbilen, så den kører med

		// Lav teksten og batteri-bjælken øverst til venstre.
		CreateHud();
	}

	// Laver "HUD'en" = de ting der altid står øverst til venstre på skærmen.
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

	// Kaldes af Godot, når der trykkes på en tast, som ingen andre har brugt.
	// (Shoppen får E først, hvis man holder ved shoppen.)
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
		if (_interactRequested)
		{
			// Tjek alle tre felter. Holder vi ved et af dem, så prøv at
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

		// Lad batteriet op, hvis vi holder stille ved laderen (det grønne felt).
		_missions.TickCharge(delta, parked && AtStop((int)MissionProgress.Stage.Charge));

		// Vis kun den gule kasse, hvis vi har last med.
		_cargo.Visible = _missions.HasCargo;

		// Opdater teksten øverst og tegn felterne igen (så det aktive felt får tyk kant).
		UpdateHud();
		QueueRedraw();
	}

	// Holder lastbilen i felt nummer "index"?
	// Svarer true, hvis lastbilens midte er højst 60 pixels fra feltets midte
	// vandret, og højst 20 pixels lodret.
	// Even the longest truck (600 px) fits in a 680x260 bay within these bounds.
	private bool AtStop(int index)
	{
		Vector2 offset = _truckShape.GlobalPosition - _stops[index].GlobalPosition;
		return Mathf.Abs(offset.X) <= 60 && Mathf.Abs(offset.Y) <= 20;
	}

	// Skriver alle teksterne øverst til venstre på ny.
	private void UpdateHud()
	{
		// Pungen.
		_money.Text = "Pung: " + _truck.Money + " kr";

		// Vælg opgave-teksten ud fra hvilket trin vi er på.
		// "switch" er en kort måde at skrive mange "if" på.
		// "_" betyder "alle andre", her trinnet Charge.
		string objective = _missions.Current switch
		{
			MissionProgress.Stage.Pickup => "1/3 Hent: parkér i det gule felt og tryk E.",
			MissionProgress.Stage.Delivery => "2/3 Aflever: parkér i det blå felt og tryk E.",
			_ => "3/3 Lad op: hold stille i det grønne felt til 80%."
		};

		// Fortæl spilleren, hvilken vej de skal køre for at nå det næste felt.
		string direction;
		int target = (int)_missions.Current; // Nummeret på det felt vi skal hen til
		float distance = _stops[target].GlobalPosition.X - _truckShape.GlobalPosition.X;
		if (AtStop(target))
			direction = " | Du er fremme";
		else
			// Er afstanden større end 0, ligger feltet til højre, ellers til venstre.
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

	// _Draw tegner de farvede felter på vejen.
	// Den kører, når vi kalder QueueRedraw() (se _PhysicsProcess).
	public override void _Draw()
	{
		for (int i = 0; i < _stops.Length; i++)
		{
			// Spring over, hvis feltet ikke er fundet endnu.
			if (_stops[i] == null) continue;

			// Et rektangel på 680 x 260 pixels med feltet i midten.
			var bay = new Rect2(_stops[i].Position - new Vector2(340, 150), new Vector2(680, 260));
			Color color = BayStyles[i].Color;

			// Tegn feltet næsten gennemsigtigt (0.18 = 18 % synligt).
			DrawRect(bay, new Color(color, 0.18f));

			// Tegn en kant om feltet. Det felt, man skal hen til nu, får
			// en tyk kant (5), de andre en tynd kant (2).
			DrawRect(bay, color, false, (int)_missions.Current == i ? 5f : 2f);
		}
	}
}
