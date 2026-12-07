using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020001EC RID: 492
	[Serializable]
	public class ConfirmPurchaseResult : PlayFabResultCommon
	{
		// Token: 0x04000A6B RID: 2667
		public List<ItemInstance> Items;

		// Token: 0x04000A6C RID: 2668
		public string OrderId;

		// Token: 0x04000A6D RID: 2669
		public DateTime PurchaseDate;
	}
}
