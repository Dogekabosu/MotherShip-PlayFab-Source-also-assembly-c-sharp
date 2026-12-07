using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002A4 RID: 676
	[Serializable]
	public class LoginWithNintendoSwitchDeviceIdRequest : PlayFabRequestCommon
	{
		// Token: 0x04000DFC RID: 3580
		public bool? CreateAccount;

		// Token: 0x04000DFD RID: 3581
		public string EncryptedRequest;

		// Token: 0x04000DFE RID: 3582
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04000DFF RID: 3583
		public string NintendoSwitchDeviceId;

		// Token: 0x04000E00 RID: 3584
		public string PlayerSecret;

		// Token: 0x04000E01 RID: 3585
		public string TitleId;
	}
}
