using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000216 RID: 534
	[Serializable]
	public class GetCharacterInventoryRequest : PlayFabRequestCommon
	{
		// Token: 0x04000C82 RID: 3202
		public string CatalogVersion;

		// Token: 0x04000C83 RID: 3203
		public string CharacterId;
	}
}
