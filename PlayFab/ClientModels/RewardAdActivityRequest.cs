using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002DB RID: 731
	[Serializable]
	public class RewardAdActivityRequest : PlayFabRequestCommon
	{
		// Token: 0x04000EE2 RID: 3810
		public string PlacementId;

		// Token: 0x04000EE3 RID: 3811
		public string RewardId;
	}
}
