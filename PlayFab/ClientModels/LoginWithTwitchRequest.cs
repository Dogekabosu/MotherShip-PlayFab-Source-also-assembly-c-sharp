using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002A9 RID: 681
	[Serializable]
	public class LoginWithTwitchRequest : PlayFabRequestCommon
	{
		// Token: 0x04000E1B RID: 3611
		public string AccessToken;

		// Token: 0x04000E1C RID: 3612
		public bool? CreateAccount;

		// Token: 0x04000E1D RID: 3613
		public string EncryptedRequest;

		// Token: 0x04000E1E RID: 3614
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04000E1F RID: 3615
		public string PlayerSecret;

		// Token: 0x04000E20 RID: 3616
		public string TitleId;
	}
}
