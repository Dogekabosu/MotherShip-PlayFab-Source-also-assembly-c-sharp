using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200021B RID: 539
	[Serializable]
	public class GetCharacterStatisticsResult : PlayFabResultCommon
	{
		// Token: 0x04000C8E RID: 3214
		public Dictionary<string, int> CharacterStatistics;
	}
}
