// "using System;" giver os adgang til Math.Min og Math.Max (se nedenfor).
using System;

// =====================================================================
// MissionProgress = reglerne for missionerne.
//
// Filen ved intet om skærmen, billeder eller taster. Den holder kun styr på:
//   - hvilket trin vi er på (hent, aflever eller lad op)
//   - hvor mange kasser vi har med
//   - hvor meget strøm der er på batteriet
//   - hvor mange ture vi har kørt
//
// Missionen kører i ring: hent -> aflever -> lad op -> hent igen ...
<<<<<<< HEAD
//
// Det er MissionManager.cs, der bruger denne fil og viser det hele på skærmen.
// =====================================================================
public sealed class MissionProgress
{
	// De tre trin i en mission. "enum" er en liste af navngivne valg.
	// Rækkefølgen betyder noget: Pickup = 0, Delivery = 1, Charge = 2.
	// Det passer med rækkefølgen af felterne i MissionManager.cs.
	public enum Stage { Pickup, Delivery, Charge }

	// Det trin vi er på lige nu. Vi starter med at skulle hente.
	// "{ get; private set; }" betyder: alle må LÆSE værdien,
	// men kun denne fil må ÆNDRE den.
	public Stage Current { get; private set; } = Stage.Pickup;

	// Hvor mange kasser lastbilen har med lige nu.
	public int Crates { get; private set; }

	// true hvis vi har mindst én kasse med, ellers false.
	public bool HasCargo => Crates > 0;

	// Hvor mange procent strøm der er på batteriet. Vi starter fuldt opladet.
	public float BatteryPercent { get; private set; } = ChargeTarget;

	// Hvor mange ture (afleveringer) vi har kørt i alt.
	public int Trips { get; private set; }

	// ---- Tal du kan ændre for at gøre spillet lettere eller sværere ----
	// "const" betyder, at tallet aldrig ændrer sig, mens spillet kører.
	public const float ChargeTarget = 80f;     // Batteriet er "fuldt" ved 80 %
	public const float ChargePerSecond = 10f;  // Hvor mange procent batteriet lader pr. sekund
	public const float TripBatteryCost = 40f;  // Hvor mange procent en tur bruger
	public const int PayPerCrate = 10000000;        // Hvor mange kr man får pr. kasse

	// Kaldes når spilleren trykker E ved et af felterne.
	//   location = hvilket felt lastbilen holder ved
	//   parked   = true hvis lastbilen holder helt stille
	//   capacity = hvor mange kasser lastbilen kan bære
	// Returnerer hvor mange penge man tjente (0 hvis intet skete)
	public int Interact(Stage location, bool parked, int capacity)
	{
		// Der sker ingenting, hvis lastbilen kører, eller hvis man
		// holder ved det forkerte felt.
		if (!parked || location != Current) return 0;

		// Trin 1: Hent. Fyld lastbilen med så mange kasser, den kan bære,
		// og gå videre til "aflever".
=======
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

>>>>>>> e255fff2bc2c316fcba5a11a4e9361d4312f6dea
		if (Current == Stage.Pickup)
		{
			// Hent kasser
			Crates = capacity;
			Current = Stage.Delivery;
			return 0;
		}

		// Trin 2: Aflever. Udregn betalingen, tøm lastbilen,
		// træk strøm fra batteriet, tæl en tur mere og gå videre til "lad op".
		if (Current == Stage.Delivery)
		{
			// Aflever kasser og få penge
			int pay = Crates * PayPerCrate;
			Crates = 0;
			// Math.Max(0, ...) sørger for, at batteriet aldrig går under 0 %.
			BatteryPercent = Math.Max(0, BatteryPercent - TripBatteryCost);
			Trips++; // ++ betyder "læg 1 til"
			Current = Stage.Charge;
			return pay;
		}

		// Trin 3 (lad op) sker ikke med E, men af sig selv i TickCharge nedenfor.
		return 0;
	}

<<<<<<< HEAD
	// Kaldes hele tiden (ca. 60 gange i sekundet) fra MissionManager.cs.
	//   delta           = hvor mange sekunder der er gået siden sidst
	//   parkedAtCharger = true hvis lastbilen holder stille i det grønne felt
=======
	// Lad batteriet op når man holder stille ved opladeren
>>>>>>> e255fff2bc2c316fcba5a11a4e9361d4312f6dea
	public void TickCharge(double delta, bool parkedAtCharger)
	{
		// Vi lader kun op, hvis vi er på trinnet "lad op" og holder stille
		// ved laderen. Ellers stopper vi her.
		if (Current != Stage.Charge || !parkedAtCharger || delta <= 0) return;

		// Læg lidt strøm på batteriet. Math.Min sørger for, at vi ikke går over 80 %.
		BatteryPercent = Math.Min(ChargeTarget, BatteryPercent + (float)delta * ChargePerSecond);
<<<<<<< HEAD

		// Når batteriet er fuldt, starter missionen forfra med at hente.
		if (BatteryPercent >= ChargeTarget) Current = Stage.Pickup;
=======
		if (BatteryPercent >= ChargeTarget) Current = Stage.Pickup; // Fuld, start forfra
>>>>>>> e255fff2bc2c316fcba5a11a4e9361d4312f6dea
	}
}
