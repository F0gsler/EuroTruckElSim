using Godot;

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
		for (int i = 0; i < _stops.Length; i++)
		{
			_stops[i] = GetNode<Marker2D>(BayStyles[i].NodeName);
			_stops[i].AddChild(new Label
			{
				Text = BayStyles[i].NodeName.ToUpperInvariant(),
				Position = new Vector2(-100, -230),
				Size = new Vector2(200, 30),
				HorizontalAlignment = HorizontalAlignment.Center
			});
		}
		// Lav en gul kasse på lastbilen (skjult fra start)
		_cargo = new Polygon2D
		{
			Polygon = new[] { new Vector2(-30, -164), new Vector2(30, -164), new Vector2(30, -104), new Vector2(-30, -104) },
			Color = Colors.Goldenrod, Visible = false
		};
		_truck.AddChild(_cargo);
		CreateHud();
	}

	// Laver teksten og batteribjælken øverst på skærmen
	private void CreateHud()
	{
		var hud = new CanvasLayer();
		AddChild(hud);
		var panel = new PanelContainer { Position = new Vector2(16, 16) };
		hud.AddChild(panel);
		var rows = new VBoxContainer();
		panel.AddChild(rows);
		_money = new Label();
		_money.AddThemeFontSizeOverride("font_size", 28);
		rows.AddChild(_money);
		rows.AddChild(new Label { Text = "A/D eller pile: kør | E: hent / aflever / shop" });
		_status = new Label();
		rows.AddChild(_status);
		_battery = new ProgressBar { CustomMinimumSize = new Vector2(400, 24), MaxValue = 100 };
		rows.AddChild(_battery);
		UpdateHud();
	}

	// Husk når der trykkes E
	public override void _UnhandledKeyInput(InputEvent @event)
	{
		if (@event is InputEventKey key && key.Pressed && !key.Echo && key.PhysicalKeycode == Key.E)
		{
			_interactRequested = true;
			GetViewport().SetInputAsHandled();
		}
	}

	// Kører mange gange i sekundet
	public override void _PhysicsProcess(double delta)
	{
		// Holder lastbilen stille?
		// Input also prevents an interaction from racing a movement tick.
		bool parked = _truck.Velocity.LengthSquared() < 1f
			&& Mathf.IsZeroApprox(Input.GetAxis("move_left", "move_right"));
		// Hvis E er trykket: hent eller aflever ved det felt vi står ved
		if (_interactRequested)
		{
			for (int i = 0; i < _stops.Length; i++)
			{
				if (AtStop(i))
					_truck.Money += _missions.Interact((MissionProgress.Stage)i, parked, _truck.Handling.Cargo);
			}
			_interactRequested = false;
		}
		// Lad op ved opladeren
		_missions.TickCharge(delta, parked && AtStop((int)MissionProgress.Stage.Charge));
		_cargo.Visible = _missions.HasCargo; // Vis kassen hvis vi har last
		UpdateHud();
		QueueRedraw(); // Tegn felterne igen
	}

	// Står lastbilen i feltet?
	// Even the longest truck (600 px) fits in a 680x260 bay within these bounds.
	private bool AtStop(int index)
	{
		Vector2 offset = _truckShape.GlobalPosition - _stops[index].GlobalPosition;
		return Mathf.Abs(offset.X) <= 60 && Mathf.Abs(offset.Y) <= 20;
	}

	// Opdater teksten på skærmen
	private void UpdateHud()
	{
		_money.Text = "Pung: " + _truck.Money + " kr";

		// Tekst for opgaven vi er i gang med
		string objective = _missions.Current switch
		{
			MissionProgress.Stage.Pickup => "1/3 Hent: parkér i det gule felt og tryk E.",
			MissionProgress.Stage.Delivery => "2/3 Aflever: parkér i det blå felt og tryk E.",
			_ => "3/3 Lad op: hold stille i det grønne felt til 80%."
		};
		// Vis hvilken vej man skal køre
		string direction;
		int target = (int)_missions.Current;
		float distance = _stops[target].GlobalPosition.X - _truckShape.GlobalPosition.X;
		if (AtStop(target))
			direction = " | Du er fremme";
		else
			direction = distance > 0 ? " | Kør HØJRE >>" : " | << Kør VENSTRE";

		_status.Text = objective + direction
			+ "\nLast: " + _missions.Crates + "/" + _truck.Handling.Cargo + " kasser"
			+ " (" + MissionProgress.PayPerCrate + " kr pr. kasse)"
			+ " | Batteri: " + Mathf.Round(_missions.BatteryPercent) + "%"
			+ " | Ture: " + _missions.Trips;
		_battery.Value = _missions.BatteryPercent;
	}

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
}
