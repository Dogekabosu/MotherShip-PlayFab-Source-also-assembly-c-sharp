using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200029E RID: 670
	[Serializable]
	public class LoginWithFacebookRequest : PlayFabRequestCommon
	{
		// Token: 0x04000DD1 RID: 3537
		public string AccessToken;

		// Token: 0x04000DD2 RID: 3538
		public bool? CreateAccount;

		// Token: 0x04000DD3 RID: 3539
		public string EncryptedRequest;

		// Token: 0x04000DD4 RID: 3540
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04000DD5 RID: 3541
		public string PlayerSecret;

		// Token: 0x04000DD6 RID: 3542
		public string TitleId;
	}
}
