using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002B7 RID: 695
	[Serializable]
	public class PayForPurchaseResult : PlayFabResultCommon
	{
		// Token: 0x04000E5A RID: 3674
		public uint CreditApplied;

		// Token: 0x04000E5B RID: 3675
		public string OrderId;

		// Token: 0x04000E5C RID: 3676
		public string ProviderData;

		// Token: 0x04000E5D RID: 3677
		public string ProviderToken;

		// Token: 0x04000E5E RID: 3678
		public string PurchaseConfirmationPageURL;

		// Token: 0x04000E5F RID: 3679
		public string PurchaseCurrency;

		// Token: 0x04000E60 RID: 3680
		public uint PurchasePrice;

		// Token: 0x04000E61 RID: 3681
		public TransactionStatus? Status;

		// Token: 0x04000E62 RID: 3682
		public Dictionary<string, int> VCAmount;

		// Token: 0x04000E63 RID: 3683
		public Dictionary<string, int> VirtualCurrency;
	}
}
