using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000299 RID: 665
	[Serializable]
	public class LoginWithAndroidDeviceIDRequest : PlayFabRequestCommon
	{
		// Token: 0x04000DB3 RID: 3507
		public string AndroidDevice;

		// Token: 0x04000DB4 RID: 3508
		public string AndroidDeviceId;

		// Token: 0x04000DB5 RID: 3509
		public bool? CreateAccount;

		// Token: 0x04000DB6 RID: 3510
		public string EncryptedRequest;

		// Token: 0x04000DB7 RID: 3511
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04000DB8 RID: 3512
		public string OS;

		// Token: 0x04000DB9 RID: 3513
		public string PlayerSecret;

		// Token: 0x04000DBA RID: 3514
		public string TitleId;
	}
}
