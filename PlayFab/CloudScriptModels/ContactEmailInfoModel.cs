using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x02000193 RID: 403
	[Serializable]
	public class ContactEmailInfoModel : PlayFabBaseModel
	{
		// Token: 0x04000812 RID: 2066
		public string EmailAddress;

		// Token: 0x04000813 RID: 2067
		public string Name;

		// Token: 0x04000814 RID: 2068
		public EmailVerificationStatus? VerificationStatus;
	}
}
