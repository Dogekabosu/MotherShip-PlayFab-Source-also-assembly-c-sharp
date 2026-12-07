using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002A3 RID: 675
	[Serializable]
	public class LoginWithNintendoAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x04000DF6 RID: 3574
		public bool? CreateAccount;

		// Token: 0x04000DF7 RID: 3575
		public string EncryptedRequest;

		// Token: 0x04000DF8 RID: 3576
		public string IdentityToken;

		// Token: 0x04000DF9 RID: 3577
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04000DFA RID: 3578
		public string PlayerSecret;

		// Token: 0x04000DFB RID: 3579
		public string TitleId;
	}
}
