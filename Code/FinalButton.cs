using Sandbox;
using Sandbox.Diagnostics;

public sealed class FinalButton : Component, Component.IPressable
{

	[Property] public GameObject ParticleGameObject { get; set; }

	public bool Press( IPressable.Event e )
	{
		// this functions as a toggle
		ParticleGameObject.Enabled = !ParticleGameObject.Enabled;

		
		
		return true;
	}
	
}
