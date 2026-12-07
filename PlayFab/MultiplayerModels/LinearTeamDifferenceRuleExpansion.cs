using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000D4 RID: 212
	[Serializable]
	public class LinearTeamDifferenceRuleExpansion : PlayFabBaseModel
	{
		// Token: 0x040005E1 RID: 1505
		public double Delta;

		// Token: 0x040005E2 RID: 1506
		public double? Limit;

		// Token: 0x040005E3 RID: 1507
		public uint SecondsBetweenExpansions;
	}
}
