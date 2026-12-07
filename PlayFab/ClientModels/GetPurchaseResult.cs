using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000258 RID: 600
	[Serializable]
	public class GetPurchaseResult : PlayFabResultCommon
	{
		// Token: 0x04000D13 RID: 3347
		public string OrderId;

		// Token: 0x04000D14 RID: 3348
		public string PaymentProvider;

		// Token: 0x04000D15 RID: 3349
		public DateTime PurchaseDate;

		// Token: 0x04000D16 RID: 3350
		public string TransactionId;

		// Token: 0x04000D17 RID: 3351
		public string TransactionStatus;
	}
}
