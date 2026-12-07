using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.InsightsModels
{
	// Token: 0x02000120 RID: 288
	[Serializable]
	public class InsightsGetDetailsResponse : PlayFabResultCommon
	{
		// Token: 0x040006B5 RID: 1717
		public uint DataUsageMb;

		// Token: 0x040006B6 RID: 1718
		public string ErrorMessage;

		// Token: 0x040006B7 RID: 1719
		public InsightsGetLimitsResponse Limits;

		// Token: 0x040006B8 RID: 1720
		public List<InsightsGetOperationStatusResponse> PendingOperations;

		// Token: 0x040006B9 RID: 1721
		public int PerformanceLevel;

		// Token: 0x040006BA RID: 1722
		public int RetentionDays;
	}
}
