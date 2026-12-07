using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000155 RID: 341
	[Serializable]
	public class RemoveMembersRequest : PlayFabRequestCommon
	{
		// Token: 0x04000740 RID: 1856
		public EntityKey Group;

		// Token: 0x04000741 RID: 1857
		public List<EntityKey> Members;

		// Token: 0x04000742 RID: 1858
		public string RoleId;
	}
}
