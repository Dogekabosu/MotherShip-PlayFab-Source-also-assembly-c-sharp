using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000E5 RID: 229
	[Serializable]
	public class ListMultiplayerServersRequest : PlayFabRequestCommon
	{
		// Token: 0x04000602 RID: 1538
		public string BuildId;

		// Token: 0x04000603 RID: 1539
		public int? PageSize;

		// Token: 0x04000604 RID: 1540
		public string Region;

		// Token: 0x04000605 RID: 1541
		public string SkipToken;
	}
}
