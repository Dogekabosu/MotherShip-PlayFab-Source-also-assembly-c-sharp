using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002A1 RID: 673
	[Serializable]
	public class LoginWithIOSDeviceIDRequest : PlayFabRequestCommon
	{
		// Token: 0x04000DE7 RID: 3559
		public bool? CreateAccount;

		// Token: 0x04000DE8 RID: 3560
		public string DeviceId;

		// Token: 0x04000DE9 RID: 3561
		public string DeviceModel;

		// Token: 0x04000DEA RID: 3562
		public string EncryptedRequest;

		// Token: 0x04000DEB RID: 3563
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04000DEC RID: 3564
		public string OS;

		// Token: 0x04000DED RID: 3565
		public string PlayerSecret;

		// Token: 0x04000DEE RID: 3566
		public string TitleId;
	}
}
