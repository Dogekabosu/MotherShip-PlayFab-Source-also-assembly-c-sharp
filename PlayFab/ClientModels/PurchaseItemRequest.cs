using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002BE RID: 702
	[Serializable]
	public class PurchaseItemRequest : PlayFabRequestCommon
	{
		// Token: 0x04000E9A RID: 3738
		public string CatalogVersion;

		// Token: 0x04000E9B RID: 3739
		public string CharacterId;

		// Token: 0x04000E9C RID: 3740
		public string ItemId;

		// Token: 0x04000E9D RID: 3741
		public int Price;

		// Token: 0x04000E9E RID: 3742
		public string StoreId;

		// Token: 0x04000E9F RID: 3743
		public string VirtualCurrency;
	}
}
