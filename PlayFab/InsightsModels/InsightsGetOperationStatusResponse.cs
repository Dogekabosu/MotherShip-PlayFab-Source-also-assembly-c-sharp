using System;
using PlayFab.SharedModels;

namespace PlayFab.InsightsModels
{
	// Token: 0x02000123 RID: 291
	[Serializable]
	public class InsightsGetOperationStatusResponse : PlayFabResultCommon
	{
		// Token: 0x040006C1 RID: 1729
		public string Message;

		// Token: 0x040006C2 RID: 1730
		public DateTime OperationCompletedTime;

		// Token: 0x040006C3 RID: 1731
		public string OperationId;

		// Token: 0x040006C4 RID: 1732
		public DateTime OperationLastUpdated;

		// Token: 0x040006C5 RID: 1733
		public DateTime OperationStartedTime;

		// Token: 0x040006C6 RID: 1734
		public string OperationType;

		// Token: 0x040006C7 RID: 1735
		public int OperationValue;

		// Token: 0x040006C8 RID: 1736
		public string Status;
	}
}
