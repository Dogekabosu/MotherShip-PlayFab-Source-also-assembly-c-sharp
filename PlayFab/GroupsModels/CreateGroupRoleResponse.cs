using System;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000134 RID: 308
	[Serializable]
	public class CreateGroupRoleResponse : PlayFabResultCommon
	{
		// Token: 0x040006F7 RID: 1783
		public int ProfileVersion;

		// Token: 0x040006F8 RID: 1784
		public string RoleId;

		// Token: 0x040006F9 RID: 1785
		public string RoleName;
	}
}
