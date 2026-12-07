using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200020E RID: 526
	[Serializable]
	public class GetAccountInfoRequest : PlayFabRequestCommon
	{
		// Token: 0x04000C71 RID: 3185
		public string Email;

		// Token: 0x04000C72 RID: 3186
		public string PlayFabId;

		// Token: 0x04000C73 RID: 3187
		public string TitleDisplayName;

		// Token: 0x04000C74 RID: 3188
		public string Username;
	}
}
