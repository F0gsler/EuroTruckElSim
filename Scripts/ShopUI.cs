using Godot;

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
		foreach (string file in DirAccess.GetFilesAt("res://Items"))
		{
			var item = GD.Load<TruckHandling>("res://Items/" + file.Replace(".remap", ""));

			var button = new Button();
			button.Text = item.Name + " - " + item.Price + " kr (fart " + item.Speed + ", cargo " + item.Cargo + " kasser)";
			button.Pressed += () => Buy(item); // Køb når man klikker
			AddChild(button);
		}
	}

	// Er lastbilen ved shoppen?
	private bool AtShop()
	{
		return Mathf.Abs(Truck.GlobalPosition.X - ShopStop.GlobalPosition.X) < 150;
	}

	// Tryk E ved shoppen for at åbne eller lukke den
	public override void _UnhandledKeyInput(InputEvent @event)
	{
		if (@event is InputEventKey key && key.Pressed && !key.Echo && key.PhysicalKeycode == Key.E && AtShop())
		{
			Visible = !Visible;
			GetViewport().SetInputAsHandled();
		}
	}

	public override void _Process(double delta)
	{
		// Luk shoppen når man kører væk
		if (Visible && !AtShop())
		{
			Visible = false;
		}
	}

	// Prøv at købe en lastbil
	private void Buy(TruckHandling item)
	{
		if (Truck.Handling == item)
		{
			// Har den allerede
			_popup.DialogText = "Du kører allerede i " + item.Name;
		}
		else if (Truck.Money < item.Price)
		{
			// Ikke penge nok
			_popup.DialogText = "Du har ikke råd til " + item.Name;
		}
		else
		{
			// Betal og skift lastbil
			Truck.Money -= item.Price;
			Truck.SetHandling(item);
			_popup.DialogText = "Du købte " + item.Name + "\nPenge tilbage: " + Truck.Money + " kr";
		}

		_popup.PopupCentered(); // Vis beskeden
	}
}
