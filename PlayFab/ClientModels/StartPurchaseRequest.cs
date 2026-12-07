using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002E8 RID: 744
	[Serializable]
	public class StartPurchaseRequest : PlayFabRequestCommon
	{
		// Token: 0x04000F0F RID: 3855
		public string CatalogVersion;

		// Token: 0x04000F10 RID: 3856
		public List<ItemPurchaseRequest> Items;

		// Token: 0x04000F11 RID: 3857
		public string StoreId;
	}
}
