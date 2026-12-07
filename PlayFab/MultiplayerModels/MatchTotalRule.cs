using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000F6 RID: 246
	[Serializable]
	public class MatchTotalRule : PlayFabBaseModel
	{
		// Token: 0x04000637 RID: 1591
		public QueueRuleAttribute Attribute;

		// Token: 0x04000638 RID: 1592
		public MatchTotalRuleExpansion Expansion;

		// Token: 0x04000639 RID: 1593
		public double Max;

		// Token: 0x0400063A RID: 1594
		public double Min;

		// Token: 0x0400063B RID: 1595
		public string Name;

		// Token: 0x0400063C RID: 1596
		public uint? SecondsUntilOptional;

		// Token: 0x0400063D RID: 1597
		public double Weight;
	}
}
