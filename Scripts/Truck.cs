using Godot;

// Lastbilen som spilleren styrer
public partial class Truck : CharacterBody2D
{
	[Export] public TruckHandling Handling; // Den lastbil-model vi kører i nu
	[Export] public int Money = 0; // Din pung

	// Kører en gang når spillet starter
	public override void _Ready()
	{
		SetHandling(Handling);
	}

	// Skifter lastbilen (bruges også af shoppen)
	public void SetHandling(TruckHandling handling)
	{
		Handling = handling;
		GetNode<Sprite2D>("Sprite2D").Texture = handling.Image; // Skift billedet
	}

	// Kører mange gange i sekundet
	public override void _PhysicsProcess(double delta)
	{
		// -1 = venstre, 1 = højre, 0 = står stille
		float retning = Input.GetAxis("move_left", "move_right");

		// Vend billedet efter hvilken vej man kører
		if (retning < 0)
		{
			GetNode<Sprite2D>("Sprite2D").FlipH = true;
		}
		else if (retning > 0)
		{
			GetNode<Sprite2D>("Sprite2D").FlipH = false;
		}

		// Flyt lastbilen
		Velocity = new Vector2(retning * Handling.Speed, 0);
		MoveAndSlide();
	}
}
