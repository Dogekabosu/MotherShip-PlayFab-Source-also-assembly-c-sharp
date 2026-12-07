using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000229 RID: 553
	[Serializable]
	public class GetLeaderboardRequest : PlayFabRequestCommon
	{
		// Token: 0x04000CBB RID: 3259
		public int? MaxResultsCount;

		// Token: 0x04000CBC RID: 3260
		public PlayerProfileViewConstraints ProfileConstraints;

		// Token: 0x04000CBD RID: 3261
		public int StartPosition;

		// Token: 0x04000CBE RID: 3262
		public string StatisticName;

		// Token: 0x04000CBF RID: 3263
		public int? Version;
	}
}
