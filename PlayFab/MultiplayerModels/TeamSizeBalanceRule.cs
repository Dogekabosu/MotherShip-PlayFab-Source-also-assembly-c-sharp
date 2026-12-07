using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000113 RID: 275
	[Serializable]
	public class TeamSizeBalanceRule : PlayFabBaseModel
	{
		// Token: 0x0400069B RID: 1691
		public CustomTeamSizeBalanceRuleExpansion CustomExpansion;

		// Token: 0x0400069C RID: 1692
		public uint Difference;

		// Token: 0x0400069D RID: 1693
		public LinearTeamSizeBalanceRuleExpansion LinearExpansion;

		// Token: 0x0400069E RID: 1694
		public string Name;

		// Token: 0x0400069F RID: 1695
		public uint? SecondsUntilOptional;
	}
}
