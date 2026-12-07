using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200029D RID: 669
	[Serializable]
	public class LoginWithFacebookInstantGamesIdRequest : PlayFabRequestCommon
	{
		// Token: 0x04000DCB RID: 3531
		public bool? CreateAccount;

		// Token: 0x04000DCC RID: 3532
		public string EncryptedRequest;

		// Token: 0x04000DCD RID: 3533
		public string FacebookInstantGamesSignature;

		// Token: 0x04000DCE RID: 3534
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04000DCF RID: 3535
		public string PlayerSecret;

		// Token: 0x04000DD0 RID: 3536
		public string TitleId;
	}
}
