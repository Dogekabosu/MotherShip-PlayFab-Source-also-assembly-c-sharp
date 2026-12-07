using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002E9 RID: 745
	[Serializable]
	public class StartPurchaseResult : PlayFabResultCommon
	{
		// Token: 0x04000F12 RID: 3858
		public List<CartItem> Contents;

		// Token: 0x04000F13 RID: 3859
		public string OrderId;

		// Token: 0x04000F14 RID: 3860
		public List<PaymentOption> PaymentOptions;

		// Token: 0x04000F15 RID: 3861
		public Dictionary<string, int> VirtualCurrencyBalances;
	}
}
