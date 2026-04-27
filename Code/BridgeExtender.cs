using Sandbox;

public sealed class BridgeExtender : Component, Component.ITriggerListener
{

	[Property] public GameObject Bridge { get; set; }
	public void OnTriggerEnter( GameObject other )
	{
		if ( other.Tags.Has( "sphere" ) )
		{
			// open the bridge
			Log.Info("Open the bridge");
			Bridge.Enabled = true;
		}
	}

	public void OnTriggerExit( GameObject other )
	{
		if ( other.Tags.Has( "sphere" ) )
		{
			// close the bridge
			Log.Info("Close the bridge");
			Bridge.Enabled = false;
		}
	}
}
