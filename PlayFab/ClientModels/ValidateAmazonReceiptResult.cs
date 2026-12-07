using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000344 RID: 836
	[Serializable]
	public class ValidateAmazonReceiptResult : PlayFabResultCommon
	{
		// Token: 0x04001003 RID: 4099
		public List<PurchaseReceiptFulfillment> Fulfillments;
	}
}
