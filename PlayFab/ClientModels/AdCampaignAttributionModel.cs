using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020001CC RID: 460
	[Serializable]
	public class AdCampaignAttributionModel : PlayFabBaseModel
	{
		// Token: 0x04000A0B RID: 2571
		public DateTime AttributedAt;

		// Token: 0x04000A0C RID: 2572
		public string CampaignId;

		// Token: 0x04000A0D RID: 2573
		public string Platform;
	}
}
