using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200022C RID: 556
	[Serializable]
	public class GetPaymentTokenResult : PlayFabResultCommon
	{
		// Token: 0x04000CC4 RID: 3268
		public string OrderId;

		// Token: 0x04000CC5 RID: 3269
		public string ProviderToken;
	}
}
