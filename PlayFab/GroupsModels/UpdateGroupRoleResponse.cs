using System;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x0200015A RID: 346
	[Serializable]
	public class UpdateGroupRoleResponse : PlayFabResultCommon
	{
		// Token: 0x04000751 RID: 1873
		public string OperationReason;

		// Token: 0x04000752 RID: 1874
		public int ProfileVersion;

		// Token: 0x04000753 RID: 1875
		public OperationTypes? SetResult;
	}
}
