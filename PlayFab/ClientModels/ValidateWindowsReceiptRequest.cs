using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000349 RID: 841
	[Serializable]
	public class ValidateWindowsReceiptRequest : PlayFabRequestCommon
	{
		// Token: 0x0400100F RID: 4111
		public string CatalogVersion;

		// Token: 0x04001010 RID: 4112
		public string CurrencyCode;

		// Token: 0x04001011 RID: 4113
		public uint PurchasePrice;

		// Token: 0x04001012 RID: 4114
		public string Receipt;
	}
}
