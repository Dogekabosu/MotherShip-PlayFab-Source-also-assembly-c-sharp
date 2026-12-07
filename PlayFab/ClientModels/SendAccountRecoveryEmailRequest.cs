using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002DE RID: 734
	[Serializable]
	public class SendAccountRecoveryEmailRequest : PlayFabRequestCommon
	{
		// Token: 0x04000EEE RID: 3822
		public string Email;

		// Token: 0x04000EEF RID: 3823
		public string EmailTemplateId;

		// Token: 0x04000EF0 RID: 3824
		public string TitleId;
	}
}
