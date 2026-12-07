using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000279 RID: 633
	[Serializable]
	public class LinkedPlatformAccountModel : PlayFabBaseModel
	{
		// Token: 0x04000D62 RID: 3426
		public string Email;

		// Token: 0x04000D63 RID: 3427
		public LoginIdentityProvider? Platform;

		// Token: 0x04000D64 RID: 3428
		public string PlatformUserId;

		// Token: 0x04000D65 RID: 3429
		public string Username;
	}
}
