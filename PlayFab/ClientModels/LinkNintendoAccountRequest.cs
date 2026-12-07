using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000286 RID: 646
	[Serializable]
	public class LinkNintendoAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D79 RID: 3449
		public bool? ForceLink;

		// Token: 0x04000D7A RID: 3450
		public string IdentityToken;
	}
}
