using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002C5 RID: 709
	[Serializable]
	public class RefreshPSNAuthTokenRequest : PlayFabRequestCommon
	{
		// Token: 0x04000EAE RID: 3758
		public string AuthCode;

		// Token: 0x04000EAF RID: 3759
		public int? IssuerId;

		// Token: 0x04000EB0 RID: 3760
		public string RedirectUri;
	}
}
