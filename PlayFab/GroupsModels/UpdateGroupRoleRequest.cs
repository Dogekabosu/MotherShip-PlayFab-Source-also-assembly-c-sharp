using System;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000159 RID: 345
	[Serializable]
	public class UpdateGroupRoleRequest : PlayFabRequestCommon
	{
		// Token: 0x0400074D RID: 1869
		public int? ExpectedProfileVersion;

		// Token: 0x0400074E RID: 1870
		public EntityKey Group;

		// Token: 0x0400074F RID: 1871
		public string RoleId;

		// Token: 0x04000750 RID: 1872
		public string RoleName;
	}
}
