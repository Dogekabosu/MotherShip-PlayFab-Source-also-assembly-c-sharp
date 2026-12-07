using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002A7 RID: 679
	[Serializable]
	public class LoginWithPSNRequest : PlayFabRequestCommon
	{
		// Token: 0x04000E0D RID: 3597
		public string AuthCode;

		// Token: 0x04000E0E RID: 3598
		public bool? CreateAccount;

		// Token: 0x04000E0F RID: 3599
		public string EncryptedRequest;

		// Token: 0x04000E10 RID: 3600
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04000E11 RID: 3601
		public int? IssuerId;

		// Token: 0x04000E12 RID: 3602
		public string PlayerSecret;

		// Token: 0x04000E13 RID: 3603
		public string RedirectUri;

		// Token: 0x04000E14 RID: 3604
		public string TitleId;
	}
}
