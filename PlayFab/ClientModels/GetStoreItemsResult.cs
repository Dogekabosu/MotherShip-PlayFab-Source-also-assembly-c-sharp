using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200025D RID: 605
	[Serializable]
	public class GetStoreItemsResult : PlayFabResultCommon
	{
		// Token: 0x04000D22 RID: 3362
		public string CatalogVersion;

		// Token: 0x04000D23 RID: 3363
		public StoreMarketingModel MarketingData;

		// Token: 0x04000D24 RID: 3364
		public SourceType? Source;

		// Token: 0x04000D25 RID: 3365
		public List<StoreItem> Store;

		// Token: 0x04000D26 RID: 3366
		public string StoreId;
	}
}
