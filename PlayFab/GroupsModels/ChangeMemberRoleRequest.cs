using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000130 RID: 304
	[Serializable]
	public class ChangeMemberRoleRequest : PlayFabRequestCommon
	{
		// Token: 0x040006E7 RID: 1767
		public string DestinationRoleId;

		// Token: 0x040006E8 RID: 1768
		public EntityKey Group;

		// Token: 0x040006E9 RID: 1769
		public List<EntityKey> Members;

		// Token: 0x040006EA RID: 1770
		public string OriginRoleId;
	}
}
