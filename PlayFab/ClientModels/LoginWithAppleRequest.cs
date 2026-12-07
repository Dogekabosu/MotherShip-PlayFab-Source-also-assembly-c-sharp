using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200029A RID: 666
	[Serializable]
	public class LoginWithAppleRequest : PlayFabRequestCommon
	{
		// Token: 0x04000DBB RID: 3515
		public bool? CreateAccount;

		// Token: 0x04000DBC RID: 3516
		public string EncryptedRequest;

		// Token: 0x04000DBD RID: 3517
		public string IdentityToken;

		// Token: 0x04000DBE RID: 3518
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04000DBF RID: 3519
		public string PlayerSecret;

		// Token: 0x04000DC0 RID: 3520
		public string TitleId;
	}
}
