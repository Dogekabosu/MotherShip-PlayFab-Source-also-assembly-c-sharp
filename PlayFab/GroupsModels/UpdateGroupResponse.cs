using System;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000158 RID: 344
	[Serializable]
	public class UpdateGroupResponse : PlayFabResultCommon
	{
		// Token: 0x0400074A RID: 1866
		public string OperationReason;

		// Token: 0x0400074B RID: 1867
		public int ProfileVersion;

		// Token: 0x0400074C RID: 1868
		public OperationTypes? SetResult;
	}
}
