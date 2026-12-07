using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200034A RID: 842
	[Serializable]
	public class ValidateWindowsReceiptResult : PlayFabResultCommon
	{
		// Token: 0x04001013 RID: 4115
		public List<PurchaseReceiptFulfillment> Fulfillments;
	}
}
