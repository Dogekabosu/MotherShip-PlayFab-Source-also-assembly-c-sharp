using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002D9 RID: 729
	[Serializable]
	public class RestoreIOSPurchasesRequest : PlayFabRequestCommon
	{
		// Token: 0x04000EDF RID: 3807
		public string CatalogVersion;

		// Token: 0x04000EE0 RID: 3808
		public string ReceiptData;
	}
}
