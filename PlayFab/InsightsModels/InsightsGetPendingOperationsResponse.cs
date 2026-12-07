using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.InsightsModels
{
	// Token: 0x02000125 RID: 293
	[Serializable]
	public class InsightsGetPendingOperationsResponse : PlayFabResultCommon
	{
		// Token: 0x040006CA RID: 1738
		public List<InsightsGetOperationStatusResponse> PendingOperations;
	}
}
