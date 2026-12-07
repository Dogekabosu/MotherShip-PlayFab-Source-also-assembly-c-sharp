using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000323 RID: 803
	[Serializable]
	public class UpdatePlayerStatisticsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000F92 RID: 3986
		public List<StatisticUpdate> Statistics;
	}
}
