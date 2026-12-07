using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002A6 RID: 678
	[Serializable]
	public class LoginWithPlayFabRequest : PlayFabRequestCommon
	{
		// Token: 0x04000E09 RID: 3593
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04000E0A RID: 3594
		public string Password;

		// Token: 0x04000E0B RID: 3595
		public string TitleId;

		// Token: 0x04000E0C RID: 3596
		public string Username;
	}
}
