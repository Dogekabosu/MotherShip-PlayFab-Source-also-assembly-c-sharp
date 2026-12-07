using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000347 RID: 839
	[Serializable]
	public class ValidateIOSReceiptRequest : PlayFabRequestCommon
	{
		// Token: 0x0400100A RID: 4106
		public string CatalogVersion;

		// Token: 0x0400100B RID: 4107
		public string CurrencyCode;

		// Token: 0x0400100C RID: 4108
		public int PurchasePrice;

		// Token: 0x0400100D RID: 4109
		public string ReceiptData;
	}
}
