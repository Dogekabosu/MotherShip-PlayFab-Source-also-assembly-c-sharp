using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000101 RID: 257
	[Serializable]
	public class RegionSelectionRule : PlayFabBaseModel
	{
		// Token: 0x04000657 RID: 1623
		public CustomRegionSelectionRuleExpansion CustomExpansion;

		// Token: 0x04000658 RID: 1624
		public LinearRegionSelectionRuleExpansion LinearExpansion;

		// Token: 0x04000659 RID: 1625
		public uint MaxLatency;

		// Token: 0x0400065A RID: 1626
		public string Name;

		// Token: 0x0400065B RID: 1627
		public string Path;

		// Token: 0x0400065C RID: 1628
		public uint? SecondsUntilOptional;

		// Token: 0x0400065D RID: 1629
		public double Weight;
	}
}
