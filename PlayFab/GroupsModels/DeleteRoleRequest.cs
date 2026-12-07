using System;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000136 RID: 310
	[Serializable]
	public class DeleteRoleRequest : PlayFabRequestCommon
	{
		// Token: 0x040006FB RID: 1787
		public EntityKey Group;

		// Token: 0x040006FC RID: 1788
		public string RoleId;
	}
}
