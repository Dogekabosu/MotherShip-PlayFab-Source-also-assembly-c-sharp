using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002DC RID: 732
	[Serializable]
	public class RewardAdActivityResult : PlayFabResultCommon
	{
		// Token: 0x04000EE4 RID: 3812
		public string AdActivityEventId;

		// Token: 0x04000EE5 RID: 3813
		public List<string> DebugResults;

		// Token: 0x04000EE6 RID: 3814
		public string PlacementId;

		// Token: 0x04000EE7 RID: 3815
		public string PlacementName;

		// Token: 0x04000EE8 RID: 3816
		public int? PlacementViewsRemaining;

		// Token: 0x04000EE9 RID: 3817
		public double? PlacementViewsResetMinutes;

		// Token: 0x04000EEA RID: 3818
		public AdRewardResults RewardResults;
	}
}
