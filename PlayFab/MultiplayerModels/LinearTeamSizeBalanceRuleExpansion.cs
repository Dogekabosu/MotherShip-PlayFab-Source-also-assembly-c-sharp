using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000D5 RID: 213
	[Serializable]
	public class LinearTeamSizeBalanceRuleExpansion : PlayFabBaseModel
	{
		// Token: 0x040005E4 RID: 1508
		public uint Delta;

		// Token: 0x040005E5 RID: 1509
		public uint? Limit;

		// Token: 0x040005E6 RID: 1510
		public uint SecondsBetweenExpansions;
	}
}
