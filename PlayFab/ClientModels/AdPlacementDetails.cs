using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020001D8 RID: 472
	[Serializable]
	public class AdPlacementDetails : PlayFabBaseModel
	{
		// Token: 0x04000A1D RID: 2589
		public string PlacementId;

		// Token: 0x04000A1E RID: 2590
		public string PlacementName;

		// Token: 0x04000A1F RID: 2591
		public int? PlacementViewsRemaining;

		// Token: 0x04000A20 RID: 2592
		public double? PlacementViewsResetMinutes;

		// Token: 0x04000A21 RID: 2593
		public string RewardAssetUrl;

		// Token: 0x04000A22 RID: 2594
		public string RewardDescription;

		// Token: 0x04000A23 RID: 2595
		public string RewardId;

		// Token: 0x04000A24 RID: 2596
		public string RewardName;
	}
}
