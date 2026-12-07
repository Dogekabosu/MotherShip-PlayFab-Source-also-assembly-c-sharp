using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020001F3 RID: 499
	[Serializable]
	public class ContactEmailInfoModel : PlayFabBaseModel
	{
		// Token: 0x04000A79 RID: 2681
		public string EmailAddress;

		// Token: 0x04000A7A RID: 2682
		public string Name;

		// Token: 0x04000A7B RID: 2683
		public EmailVerificationStatus? VerificationStatus;
	}
}
