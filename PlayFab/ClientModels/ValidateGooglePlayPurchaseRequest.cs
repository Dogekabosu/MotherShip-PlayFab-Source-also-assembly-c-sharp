using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000345 RID: 837
	[Serializable]
	public class ValidateGooglePlayPurchaseRequest : PlayFabRequestCommon
	{
		// Token: 0x04001004 RID: 4100
		public string CatalogVersion;

		// Token: 0x04001005 RID: 4101
		public string CurrencyCode;

		// Token: 0x04001006 RID: 4102
		public uint? PurchasePrice;

		// Token: 0x04001007 RID: 4103
		public string ReceiptJson;

		// Token: 0x04001008 RID: 4104
		public string Signature;
	}
}
