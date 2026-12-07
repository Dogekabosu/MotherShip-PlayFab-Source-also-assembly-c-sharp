using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000E6 RID: 230
	[Serializable]
	public class ListMultiplayerServersResponse : PlayFabResultCommon
	{
		// Token: 0x04000606 RID: 1542
		public List<MultiplayerServerSummary> MultiplayerServerSummaries;

		// Token: 0x04000607 RID: 1543
		public int PageSize;

		// Token: 0x04000608 RID: 1544
		public string SkipToken;
	}
}
