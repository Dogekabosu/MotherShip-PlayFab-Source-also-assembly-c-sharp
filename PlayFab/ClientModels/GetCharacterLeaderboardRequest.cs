using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000218 RID: 536
	[Serializable]
	public class GetCharacterLeaderboardRequest : PlayFabRequestCommon
	{
		// Token: 0x04000C88 RID: 3208
		public string CharacterType;

		// Token: 0x04000C89 RID: 3209
		public int? MaxResultsCount;

		// Token: 0x04000C8A RID: 3210
		public int StartPosition;

		// Token: 0x04000C8B RID: 3211
		public string StatisticName;
	}
}
