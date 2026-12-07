using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002CA RID: 714
	[Serializable]
	public class RegisterPlayFabUserRequest : PlayFabRequestCommon
	{
		// Token: 0x04000EC0 RID: 3776
		public string DisplayName;

		// Token: 0x04000EC1 RID: 3777
		public string Email;

		// Token: 0x04000EC2 RID: 3778
		public string EncryptedRequest;

		// Token: 0x04000EC3 RID: 3779
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04000EC4 RID: 3780
		public string Password;

		// Token: 0x04000EC5 RID: 3781
		public string PlayerSecret;

		// Token: 0x04000EC6 RID: 3782
		public bool? RequireBothUsernameAndEmail;

		// Token: 0x04000EC7 RID: 3783
		public string TitleId;

		// Token: 0x04000EC8 RID: 3784
		public string Username;
	}
}
