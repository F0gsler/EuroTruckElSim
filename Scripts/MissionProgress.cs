using System;

// Game rules independent of the scene and input.
// Missionen kører i ring: hent -> aflever -> lad op -> hent igen ...
// Her er kun reglerne og tallene. MissionManager viser dem på skærmen.
public sealed class MissionProgress
{
	// De tre trin i missionen
	public enum Stage { Pickup, Delivery, Charge }

	public Stage Current { get; private set; } = Stage.Pickup; // Trinnet vi er på nu
	public int Crates { get; private set; }                    // Kasser på lastbilen
	public bool HasCargo => Crates > 0;                        // Har vi last?
	public float BatteryPercent { get; private set; } = ChargeTarget; // Batteri i procent
	public int Trips { get; private set; }                     // Antal ture

	// Tal der styrer spillet
	public const float ChargeTarget = 80f;     // Batteri skal op på 80%
	public const float ChargePerSecond = 10f;  // Opladning pr. sekund
	public const float TripBatteryCost = 40f;  // Batteri en tur bruger
	public const int PayPerCrate = 100;        // Kr pr. kasse

	// Kaldes når man trykker E ved et felt
	// Returnerer hvor mange penge man tjente (0 hvis intet skete)
	public int Interact(Stage location, bool parked, int capacity)
	{
		// Intet sker hvis man kører eller står ved det forkerte felt
		if (!parked || location != Current) return 0;

		if (Current == Stage.Pickup)
		{
			// Hent kasser
			Crates = capacity;
			Current = Stage.Delivery;
			return 0;
		}
		if (Current == Stage.Delivery)
		{
			// Aflever kasser og få penge
			int pay = Crates * PayPerCrate;
			Crates = 0;
			BatteryPercent = Math.Max(0, BatteryPercent - TripBatteryCost);
			Trips++;
			Current = Stage.Charge;
			return pay;
		}
		return 0;
	}

	// Lad batteriet op når man holder stille ved opladeren
	public void TickCharge(double delta, bool parkedAtCharger)
	{
		if (Current != Stage.Charge || !parkedAtCharger || delta <= 0) return;
		BatteryPercent = Math.Min(ChargeTarget, BatteryPercent + (float)delta * ChargePerSecond);
		if (BatteryPercent >= ChargeTarget) Current = Stage.Pickup; // Fuld, start forfra
	}
}
