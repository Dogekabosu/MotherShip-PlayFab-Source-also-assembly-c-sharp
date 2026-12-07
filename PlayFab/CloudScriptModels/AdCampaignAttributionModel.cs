using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x02000191 RID: 401
	[Serializable]
	public class AdCampaignAttributionModel : PlayFabBaseModel
	{
		// Token: 0x0400080B RID: 2059
		public DateTime AttributedAt;

		// Token: 0x0400080C RID: 2060
		public string CampaignId;

		// Token: 0x0400080D RID: 2061
		public string Platform;
	}
}
