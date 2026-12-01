using I2.Loc;
using UnityEngine;

namespace GA
{
	[RequireComponent(typeof(Localize))]
	public class PlatformVibrationLabel : MonoBehaviour
	{
		private void Awake()
		{
			EPlatform platform = PlatformManager.GetPlatform();
			GetComponent<Localize>().SetTerm(platform switch
			{
				EPlatform.NintendoSwitch => "Nintendo_HDRumble", 
				EPlatform.NintendoSwitch2 => "Nintendo_HDRumble2", 
				_ => "Xbox_Vibration", 
			});
		}
	}
}
