using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002A2 RID: 674
	[Serializable]
	public class LoginWithKongregateRequest : PlayFabRequestCommon
	{
		// Token: 0x04000DEF RID: 3567
		public string AuthTicket;

		// Token: 0x04000DF0 RID: 3568
		public bool? CreateAccount;

		// Token: 0x04000DF1 RID: 3569
		public string EncryptedRequest;

		// Token: 0x04000DF2 RID: 3570
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04000DF3 RID: 3571
		public string KongregateId;

		// Token: 0x04000DF4 RID: 3572
		public string PlayerSecret;

		// Token: 0x04000DF5 RID: 3573
		public string TitleId;
	}
}
