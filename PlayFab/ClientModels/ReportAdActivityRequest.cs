using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002D5 RID: 725
	[Serializable]
	public class ReportAdActivityRequest : PlayFabRequestCommon
	{
		// Token: 0x04000ED9 RID: 3801
		public AdActivity Activity;

		// Token: 0x04000EDA RID: 3802
		public string PlacementId;

		// Token: 0x04000EDB RID: 3803
		public string RewardId;
	}
}
