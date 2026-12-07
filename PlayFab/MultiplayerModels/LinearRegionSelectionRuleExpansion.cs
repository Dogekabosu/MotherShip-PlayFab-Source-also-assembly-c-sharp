using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000D2 RID: 210
	[Serializable]
	public class LinearRegionSelectionRuleExpansion : PlayFabBaseModel
	{
		// Token: 0x040005DC RID: 1500
		public uint Delta;

		// Token: 0x040005DD RID: 1501
		public uint Limit;

		// Token: 0x040005DE RID: 1502
		public uint SecondsBetweenExpansions;
	}
}
