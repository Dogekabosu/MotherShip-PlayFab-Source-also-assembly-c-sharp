using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000EF RID: 239
	[Serializable]
	public class ListVirtualMachineSummariesRequest : PlayFabRequestCommon
	{
		// Token: 0x04000616 RID: 1558
		public string BuildId;

		// Token: 0x04000617 RID: 1559
		public int? PageSize;

		// Token: 0x04000618 RID: 1560
		public string Region;

		// Token: 0x04000619 RID: 1561
		public string SkipToken;
	}
}
