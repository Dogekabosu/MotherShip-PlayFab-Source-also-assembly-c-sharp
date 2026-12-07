using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200029B RID: 667
	[Serializable]
	public class LoginWithCustomIDRequest : PlayFabRequestCommon
	{
		// Token: 0x04000DC1 RID: 3521
		public bool? CreateAccount;

		// Token: 0x04000DC2 RID: 3522
		public string CustomId;

		// Token: 0x04000DC3 RID: 3523
		public string EncryptedRequest;

		// Token: 0x04000DC4 RID: 3524
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04000DC5 RID: 3525
		public string PlayerSecret;

		// Token: 0x04000DC6 RID: 3526
		public string TitleId;
	}
}
