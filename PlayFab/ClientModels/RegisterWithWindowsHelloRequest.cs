using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002CC RID: 716
	[Serializable]
	public class RegisterWithWindowsHelloRequest : PlayFabRequestCommon
	{
		// Token: 0x04000ECE RID: 3790
		public string DeviceName;

		// Token: 0x04000ECF RID: 3791
		public string EncryptedRequest;

		// Token: 0x04000ED0 RID: 3792
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04000ED1 RID: 3793
		public string PlayerSecret;

		// Token: 0x04000ED2 RID: 3794
		public string PublicKey;

		// Token: 0x04000ED3 RID: 3795
		public string TitleId;

		// Token: 0x04000ED4 RID: 3796
		public string UserName;
	}
}
