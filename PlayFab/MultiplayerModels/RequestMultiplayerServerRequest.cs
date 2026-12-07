using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000104 RID: 260
	[Serializable]
	public class RequestMultiplayerServerRequest : PlayFabRequestCommon
	{
		// Token: 0x0400065F RID: 1631
		public BuildAliasParams BuildAliasParams;

		// Token: 0x04000660 RID: 1632
		public string BuildId;

		// Token: 0x04000661 RID: 1633
		public List<string> InitialPlayers;

		// Token: 0x04000662 RID: 1634
		public List<string> PreferredRegions;

		// Token: 0x04000663 RID: 1635
		public string SessionCookie;

		// Token: 0x04000664 RID: 1636
		public string SessionId;
	}
}
