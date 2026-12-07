using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200027A RID: 634
	[Serializable]
	public class LinkFacebookAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D66 RID: 3430
		public string AccessToken;

		// Token: 0x04000D67 RID: 3431
		public bool? ForceLink;
	}
}
