using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020001D5 RID: 469
	[Serializable]
	public class AddUsernamePasswordRequest : PlayFabRequestCommon
	{
		// Token: 0x04000A17 RID: 2583
		public string Email;

		// Token: 0x04000A18 RID: 2584
		public string Password;

		// Token: 0x04000A19 RID: 2585
		public string Username;
	}
}
