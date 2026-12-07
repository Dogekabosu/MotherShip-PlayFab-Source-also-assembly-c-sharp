using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000238 RID: 568
	[Serializable]
	public class GetPlayerStatisticsResult : PlayFabResultCommon
	{
		// Token: 0x04000CEE RID: 3310
		public List<StatisticValue> Statistics;
	}
}
