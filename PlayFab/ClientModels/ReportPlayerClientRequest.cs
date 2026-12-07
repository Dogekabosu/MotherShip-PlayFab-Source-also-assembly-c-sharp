using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002D7 RID: 727
	[Serializable]
	public class ReportPlayerClientRequest : PlayFabRequestCommon
	{
		// Token: 0x04000EDC RID: 3804
		public string Comment;

		// Token: 0x04000EDD RID: 3805
		public string ReporteeId;
	}
}
