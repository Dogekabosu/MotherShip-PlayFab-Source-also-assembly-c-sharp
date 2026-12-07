using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000D1 RID: 209
	[Serializable]
	public class LinearDifferenceRuleExpansion : PlayFabBaseModel
	{
		// Token: 0x040005D9 RID: 1497
		public double Delta;

		// Token: 0x040005DA RID: 1498
		public double? Limit;

		// Token: 0x040005DB RID: 1499
		public uint SecondsBetweenExpansions;
	}
}
