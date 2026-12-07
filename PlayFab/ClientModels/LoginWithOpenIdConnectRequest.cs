using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002A5 RID: 677
	[Serializable]
	public class LoginWithOpenIdConnectRequest : PlayFabRequestCommon
	{
		// Token: 0x04000E02 RID: 3586
		public string ConnectionId;

		// Token: 0x04000E03 RID: 3587
		public bool? CreateAccount;

		// Token: 0x04000E04 RID: 3588
		public string EncryptedRequest;

		// Token: 0x04000E05 RID: 3589
		public string IdToken;

		// Token: 0x04000E06 RID: 3590
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04000E07 RID: 3591
		public string PlayerSecret;

		// Token: 0x04000E08 RID: 3592
		public string TitleId;
	}
}
