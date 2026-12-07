using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000343 RID: 835
	[Serializable]
	public class ValidateAmazonReceiptRequest : PlayFabRequestCommon
	{
		// Token: 0x04000FFE RID: 4094
		public string CatalogVersion;

		// Token: 0x04000FFF RID: 4095
		public string CurrencyCode;

		// Token: 0x04001000 RID: 4096
		public int PurchasePrice;

		// Token: 0x04001001 RID: 4097
		public string ReceiptId;

		// Token: 0x04001002 RID: 4098
		public string UserId;
	}
}
