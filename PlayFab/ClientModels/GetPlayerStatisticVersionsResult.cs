using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200023A RID: 570
	[Serializable]
	public class GetPlayerStatisticVersionsResult : PlayFabResultCommon
	{
		// Token: 0x04000CF0 RID: 3312
		public List<PlayerStatisticVersion> StatisticVersions;
	}
}
