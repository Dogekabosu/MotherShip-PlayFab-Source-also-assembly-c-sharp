using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000AB RID: 171
	[Serializable]
	public class DynamicStandbyThreshold : PlayFabBaseModel
	{
		// Token: 0x04000575 RID: 1397
		public double Multiplier;

		// Token: 0x04000576 RID: 1398
		public double TriggerThresholdPercentage;
	}
}
