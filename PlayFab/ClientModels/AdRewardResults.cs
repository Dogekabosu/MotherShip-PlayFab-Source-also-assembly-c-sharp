using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020001DA RID: 474
	[Serializable]
	public class AdRewardResults : PlayFabBaseModel
	{
		// Token: 0x04000A29 RID: 2601
		public List<AdRewardItemGranted> GrantedItems;

		// Token: 0x04000A2A RID: 2602
		public Dictionary<string, int> GrantedVirtualCurrencies;

		// Token: 0x04000A2B RID: 2603
		public Dictionary<string, int> IncrementedStatistics;
	}
}
