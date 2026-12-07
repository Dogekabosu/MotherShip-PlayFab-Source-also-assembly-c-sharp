using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200028E RID: 654
	[Serializable]
	public class LinkTwitchAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D86 RID: 3462
		public string AccessToken;

		// Token: 0x04000D87 RID: 3463
		public bool? ForceLink;
	}
}
