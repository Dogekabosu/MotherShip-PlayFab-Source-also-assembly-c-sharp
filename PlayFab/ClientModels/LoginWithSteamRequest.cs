using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002A8 RID: 680
	[Serializable]
	public class LoginWithSteamRequest : PlayFabRequestCommon
	{
		// Token: 0x04000E15 RID: 3605
		public bool? CreateAccount;

		// Token: 0x04000E16 RID: 3606
		public string EncryptedRequest;

		// Token: 0x04000E17 RID: 3607
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04000E18 RID: 3608
		public string PlayerSecret;

		// Token: 0x04000E19 RID: 3609
		public string SteamTicket;

		// Token: 0x04000E1A RID: 3610
		public string TitleId;
	}
}
