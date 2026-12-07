using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200028C RID: 652
	[Serializable]
	public class LinkSteamAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D84 RID: 3460
		public bool? ForceLink;

		// Token: 0x04000D85 RID: 3461
		public string SteamTicket;
	}
}
