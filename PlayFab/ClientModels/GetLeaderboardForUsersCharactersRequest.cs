using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000227 RID: 551
	[Serializable]
	public class GetLeaderboardForUsersCharactersRequest : PlayFabRequestCommon
	{
		// Token: 0x04000CB8 RID: 3256
		public int MaxResultsCount;

		// Token: 0x04000CB9 RID: 3257
		public string StatisticName;
	}
}
