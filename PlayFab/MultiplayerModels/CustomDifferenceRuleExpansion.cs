using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200009D RID: 157
	[Serializable]
	public class CustomDifferenceRuleExpansion : PlayFabBaseModel
	{
		// Token: 0x04000553 RID: 1363
		public List<OverrideDouble> DifferenceOverrides;

		// Token: 0x04000554 RID: 1364
		public uint SecondsBetweenExpansions;
	}
}
