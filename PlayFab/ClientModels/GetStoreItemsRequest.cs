using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200025C RID: 604
	[Serializable]
	public class GetStoreItemsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D20 RID: 3360
		public string CatalogVersion;

		// Token: 0x04000D21 RID: 3361
		public string StoreId;
	}
}
