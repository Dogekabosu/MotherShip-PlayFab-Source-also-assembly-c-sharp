using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000321 RID: 801
	[Serializable]
	public class UpdateCharacterStatisticsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000F90 RID: 3984
		public string CharacterId;

		// Token: 0x04000F91 RID: 3985
		public Dictionary<string, int> CharacterStatistics;
	}
}
