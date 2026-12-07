using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x020001A0 RID: 416
	[Serializable]
	public class LinkedPlatformAccountModel : PlayFabBaseModel
	{
		// Token: 0x04000940 RID: 2368
		public string Email;

		// Token: 0x04000941 RID: 2369
		public LoginIdentityProvider? Platform;

		// Token: 0x04000942 RID: 2370
		public string PlatformUserId;

		// Token: 0x04000943 RID: 2371
		public string Username;
	}
}
