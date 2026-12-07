using System;
using PlayFab.SharedModels;

namespace PlayFab.InsightsModels
{
	// Token: 0x02000126 RID: 294
	[Serializable]
	public class InsightsOperationResponse : PlayFabResultCommon
	{
		// Token: 0x040006CB RID: 1739
		public string Message;

		// Token: 0x040006CC RID: 1740
		public string OperationId;

		// Token: 0x040006CD RID: 1741
		public string OperationType;
	}
}
