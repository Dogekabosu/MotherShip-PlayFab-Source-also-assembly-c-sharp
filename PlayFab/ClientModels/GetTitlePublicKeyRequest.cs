using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000264 RID: 612
	[Serializable]
	public class GetTitlePublicKeyRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D2C RID: 3372
		public string TitleId;

		// Token: 0x04000D2D RID: 3373
		public string TitleSharedSecret;
	}
}
