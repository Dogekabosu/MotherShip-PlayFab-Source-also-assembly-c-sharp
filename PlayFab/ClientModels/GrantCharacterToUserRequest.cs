using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200026F RID: 623
	[Serializable]
	public class GrantCharacterToUserRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D3F RID: 3391
		public string CatalogVersion;

		// Token: 0x04000D40 RID: 3392
		public string CharacterName;

		// Token: 0x04000D41 RID: 3393
		public string ItemId;
	}
}
