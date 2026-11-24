using LSTools;

public class VibrationsManager : AModule
{
	protected override void HandleInitialization()
	{
	}

	protected override void HandleUninitialization()
	{
	}

	public void Selection()
	{
		Taptic.Selection();
	}

	public void HeavyImpact()
	{
		Taptic.Heavy();
	}

	public void MediumImpact()
	{
		Taptic.Medium();
	}

	public void TurnOnVibrations()
	{
		Taptic.tapticOn = true;
	}

	public void TurnOffVibrations()
	{
		Taptic.tapticOn = false;
	}
}
