using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000141 RID: 321
	[Serializable]
	public class GroupWithRoles : PlayFabBaseModel
	{
		// Token: 0x04000719 RID: 1817
		public EntityKey Group;

		// Token: 0x0400071A RID: 1818
		public string GroupName;

		// Token: 0x0400071B RID: 1819
		public int ProfileVersion;

		// Token: 0x0400071C RID: 1820
		public List<GroupRole> Roles;
	}
}
