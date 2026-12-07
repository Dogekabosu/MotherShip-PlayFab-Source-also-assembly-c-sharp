using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x0200012C RID: 300
	[Serializable]
	public class AddMembersRequest : PlayFabRequestCommon
	{
		// Token: 0x040006DC RID: 1756
		public EntityKey Group;

		// Token: 0x040006DD RID: 1757
		public List<EntityKey> Members;

		// Token: 0x040006DE RID: 1758
		public string RoleId;
	}
}
