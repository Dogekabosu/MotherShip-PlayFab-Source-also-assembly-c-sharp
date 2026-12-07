using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200027C RID: 636
	[Serializable]
	public class LinkFacebookInstantGamesIdRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D68 RID: 3432
		public string FacebookInstantGamesSignature;

		// Token: 0x04000D69 RID: 3433
		public bool? ForceLink;
	}
}
