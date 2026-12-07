using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000284 RID: 644
	[Serializable]
	public class LinkKongregateAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D76 RID: 3446
		public string AuthTicket;

		// Token: 0x04000D77 RID: 3447
		public bool? ForceLink;

		// Token: 0x04000D78 RID: 3448
		public string KongregateId;
	}
}
