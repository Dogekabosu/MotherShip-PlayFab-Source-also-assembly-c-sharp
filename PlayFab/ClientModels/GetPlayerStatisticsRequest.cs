using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000237 RID: 567
	[Serializable]
	public class GetPlayerStatisticsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000CEC RID: 3308
		public List<string> StatisticNames;

		// Token: 0x04000CED RID: 3309
		public List<StatisticNameVersion> StatisticNameVersions;
	}
}
