using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002AB RID: 683
	[Serializable]
	public class LoginWithXboxRequest : PlayFabRequestCommon
	{
		// Token: 0x04000E25 RID: 3621
		public bool? CreateAccount;

		// Token: 0x04000E26 RID: 3622
		public string EncryptedRequest;

		// Token: 0x04000E27 RID: 3623
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04000E28 RID: 3624
		public string PlayerSecret;

		// Token: 0x04000E29 RID: 3625
		public string TitleId;

		// Token: 0x04000E2A RID: 3626
		public string XboxToken;
	}
}
