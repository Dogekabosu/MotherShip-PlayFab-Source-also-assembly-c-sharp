using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000289 RID: 649
	[Serializable]
	public class LinkOpenIdConnectRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D7D RID: 3453
		public string ConnectionId;

		// Token: 0x04000D7E RID: 3454
		public bool? ForceLink;

		// Token: 0x04000D7F RID: 3455
		public string IdToken;
	}
}
