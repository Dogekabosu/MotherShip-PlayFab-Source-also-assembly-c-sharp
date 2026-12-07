using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200009E RID: 158
	[Serializable]
	public class CustomRegionSelectionRuleExpansion : PlayFabBaseModel
	{
		// Token: 0x04000555 RID: 1365
		public List<OverrideUnsignedInt> MaxLatencyOverrides;

		// Token: 0x04000556 RID: 1366
		public uint SecondsBetweenExpansions;
	}
}
