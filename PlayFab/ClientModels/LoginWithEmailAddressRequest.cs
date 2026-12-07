using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200029C RID: 668
	[Serializable]
	public class LoginWithEmailAddressRequest : PlayFabRequestCommon
	{
		// Token: 0x04000DC7 RID: 3527
		public string Email;

		// Token: 0x04000DC8 RID: 3528
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04000DC9 RID: 3529
		public string Password;

		// Token: 0x04000DCA RID: 3530
		public string TitleId;
	}
}
