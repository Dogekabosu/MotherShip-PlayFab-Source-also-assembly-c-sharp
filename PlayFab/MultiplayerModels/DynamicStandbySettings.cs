using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000AA RID: 170
	[Serializable]
	public class DynamicStandbySettings : PlayFabBaseModel
	{
		// Token: 0x04000572 RID: 1394
		public List<DynamicStandbyThreshold> DynamicFloorMultiplierThresholds;

		// Token: 0x04000573 RID: 1395
		public bool IsEnabled;

		// Token: 0x04000574 RID: 1396
		public int? RampDownSeconds;
	}
}
