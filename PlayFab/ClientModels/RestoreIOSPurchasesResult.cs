using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002DA RID: 730
	[Serializable]
	public class RestoreIOSPurchasesResult : PlayFabResultCommon
	{
		// Token: 0x04000EE1 RID: 3809
		public List<PurchaseReceiptFulfillment> Fulfillments;
	}
}
