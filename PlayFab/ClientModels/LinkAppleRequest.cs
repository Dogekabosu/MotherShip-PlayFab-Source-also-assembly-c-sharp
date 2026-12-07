using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000276 RID: 630
	[Serializable]
	public class LinkAppleRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D5E RID: 3422
		public bool? ForceLink;

		// Token: 0x04000D5F RID: 3423
		public string IdentityToken;
	}
}
