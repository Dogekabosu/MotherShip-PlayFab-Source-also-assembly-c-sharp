using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002BF RID: 703
	[Serializable]
	public class PurchaseItemResult : PlayFabResultCommon
	{
		// Token: 0x04000EA0 RID: 3744
		public List<ItemInstance> Items;
	}
}
