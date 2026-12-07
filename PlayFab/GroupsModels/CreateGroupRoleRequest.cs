using System;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000133 RID: 307
	[Serializable]
	public class CreateGroupRoleRequest : PlayFabRequestCommon
	{
		// Token: 0x040006F4 RID: 1780
		public EntityKey Group;

		// Token: 0x040006F5 RID: 1781
		public string RoleId;

		// Token: 0x040006F6 RID: 1782
		public string RoleName;
	}
}
