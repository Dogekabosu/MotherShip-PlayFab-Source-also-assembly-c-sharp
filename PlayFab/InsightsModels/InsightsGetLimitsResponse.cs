using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.InsightsModels
{
	// Token: 0x02000121 RID: 289
	[Serializable]
	public class InsightsGetLimitsResponse : PlayFabResultCommon
	{
		// Token: 0x040006BB RID: 1723
		public int DefaultPerformanceLevel;

		// Token: 0x040006BC RID: 1724
		public int DefaultStorageRetentionDays;

		// Token: 0x040006BD RID: 1725
		public int StorageMaxRetentionDays;

		// Token: 0x040006BE RID: 1726
		public int StorageMinRetentionDays;

		// Token: 0x040006BF RID: 1727
		public List<InsightsPerformanceLevel> SubMeters;
	}
}
