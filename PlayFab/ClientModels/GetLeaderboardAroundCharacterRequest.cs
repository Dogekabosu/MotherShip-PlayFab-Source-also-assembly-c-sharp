using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000223 RID: 547
	[Serializable]
	public class GetLeaderboardAroundCharacterRequest : PlayFabRequestCommon
	{
		// Token: 0x04000CAB RID: 3243
		public string CharacterId;

		// Token: 0x04000CAC RID: 3244
		public string CharacterType;

		// Token: 0x04000CAD RID: 3245
		public int? MaxResultsCount;

		// Token: 0x04000CAE RID: 3246
		public string StatisticName;
	}
}
