using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000A0 RID: 160
	[Serializable]
	public class CustomTeamDifferenceRuleExpansion : PlayFabBaseModel
	{
		// Token: 0x04000559 RID: 1369
		public List<OverrideDouble> DifferenceOverrides;

		// Token: 0x0400055A RID: 1370
		public uint SecondsBetweenExpansions;
	}
}
