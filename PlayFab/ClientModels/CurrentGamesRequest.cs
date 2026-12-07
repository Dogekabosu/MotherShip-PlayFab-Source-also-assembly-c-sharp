using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020001FA RID: 506
	[Serializable]
	public class CurrentGamesRequest : PlayFabRequestCommon
	{
		// Token: 0x04000C24 RID: 3108
		public string BuildVersion;

		// Token: 0x04000C25 RID: 3109
		public string GameMode;

		// Token: 0x04000C26 RID: 3110
		public Region? Region;

		// Token: 0x04000C27 RID: 3111
		public string StatisticName;

		// Token: 0x04000C28 RID: 3112
		public CollectionFilter TagFilter;
	}
}
