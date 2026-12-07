using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000139 RID: 313
	[Serializable]
	public class EntityMemberRole : PlayFabBaseModel
	{
		// Token: 0x040006FF RID: 1791
		public List<EntityWithLineage> Members;

		// Token: 0x04000700 RID: 1792
		public string RoleId;

		// Token: 0x04000701 RID: 1793
		public string RoleName;
	}
}
