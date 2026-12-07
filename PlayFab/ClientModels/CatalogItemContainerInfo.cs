using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020001E5 RID: 485
	[Serializable]
	public class CatalogItemContainerInfo : PlayFabBaseModel
	{
		// Token: 0x04000A53 RID: 2643
		public List<string> ItemContents;

		// Token: 0x04000A54 RID: 2644
		public string KeyItemId;

		// Token: 0x04000A55 RID: 2645
		public List<string> ResultTableContents;

		// Token: 0x04000A56 RID: 2646
		public Dictionary<string, uint> VirtualCurrencyContents;
	}
}
