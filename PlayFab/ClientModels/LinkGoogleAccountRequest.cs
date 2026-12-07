using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000280 RID: 640
	[Serializable]
	public class LinkGoogleAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D70 RID: 3440
		public bool? ForceLink;

		// Token: 0x04000D71 RID: 3441
		public string ServerAuthCode;
	}
}
