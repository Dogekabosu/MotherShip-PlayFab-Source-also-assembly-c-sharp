using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000346 RID: 838
	[Serializable]
	public class ValidateGooglePlayPurchaseResult : PlayFabResultCommon
	{
		// Token: 0x04001009 RID: 4105
		public List<PurchaseReceiptFulfillment> Fulfillments;
	}
}
