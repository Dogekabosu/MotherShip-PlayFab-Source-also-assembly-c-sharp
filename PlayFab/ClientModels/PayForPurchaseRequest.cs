using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002B6 RID: 694
	[Serializable]
	public class PayForPurchaseRequest : PlayFabRequestCommon
	{
		// Token: 0x04000E56 RID: 3670
		public string Currency;

		// Token: 0x04000E57 RID: 3671
		public string OrderId;

		// Token: 0x04000E58 RID: 3672
		public string ProviderName;

		// Token: 0x04000E59 RID: 3673
		public string ProviderTransactionId;
	}
}
