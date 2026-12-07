using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000C5 RID: 197
	[Serializable]
	public class GetQueueStatisticsResult : PlayFabResultCommon
	{
		// Token: 0x040005C0 RID: 1472
		public uint? NumberOfPlayersMatching;

		// Token: 0x040005C1 RID: 1473
		public Statistics TimeToMatchStatisticsInSeconds;
	}
}
