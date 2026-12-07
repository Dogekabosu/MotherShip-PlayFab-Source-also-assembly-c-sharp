using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000213 RID: 531
	[Serializable]
	public class GetCatalogItemsResult : PlayFabResultCommon
	{
		// Token: 0x04000C7A RID: 3194
		public List<CatalogItem> Catalog;
	}
}
