using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000348 RID: 840
	[Serializable]
	public class ValidateIOSReceiptResult : PlayFabResultCommon
	{
		// Token: 0x0400100E RID: 4110
		public List<PurchaseReceiptFulfillment> Fulfillments;
	}
}
