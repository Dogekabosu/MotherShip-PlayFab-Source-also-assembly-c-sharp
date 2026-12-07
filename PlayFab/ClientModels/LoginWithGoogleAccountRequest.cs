using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002A0 RID: 672
	[Serializable]
	public class LoginWithGoogleAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x04000DE1 RID: 3553
		public bool? CreateAccount;

		// Token: 0x04000DE2 RID: 3554
		public string EncryptedRequest;

		// Token: 0x04000DE3 RID: 3555
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04000DE4 RID: 3556
		public string PlayerSecret;

		// Token: 0x04000DE5 RID: 3557
		public string ServerAuthCode;

		// Token: 0x04000DE6 RID: 3558
		public string TitleId;
	}
}
