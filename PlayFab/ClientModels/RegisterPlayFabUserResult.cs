using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002CB RID: 715
	[Serializable]
	public class RegisterPlayFabUserResult : PlayFabLoginResultCommon
	{
		// Token: 0x04000EC9 RID: 3785
		public EntityTokenResponse EntityToken;

		// Token: 0x04000ECA RID: 3786
		public string PlayFabId;

		// Token: 0x04000ECB RID: 3787
		public string SessionTicket;

		// Token: 0x04000ECC RID: 3788
		public UserSettings SettingsForUser;

		// Token: 0x04000ECD RID: 3789
		public string Username;
	}
}
