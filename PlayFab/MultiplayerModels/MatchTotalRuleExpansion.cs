using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000F7 RID: 247
	[Serializable]
	public class MatchTotalRuleExpansion : PlayFabBaseModel
	{
		// Token: 0x0400063E RID: 1598
		public List<OverrideDouble> MaxOverrides;

		// Token: 0x0400063F RID: 1599
		public List<OverrideDouble> MinOverrides;

		// Token: 0x04000640 RID: 1600
		public uint SecondsBetweenExpansions;
	}
}
