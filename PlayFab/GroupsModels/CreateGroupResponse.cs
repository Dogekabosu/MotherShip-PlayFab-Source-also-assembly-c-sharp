using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000132 RID: 306
	[Serializable]
	public class CreateGroupResponse : PlayFabResultCommon
	{
		// Token: 0x040006ED RID: 1773
		public string AdminRoleId;

		// Token: 0x040006EE RID: 1774
		public DateTime Created;

		// Token: 0x040006EF RID: 1775
		public EntityKey Group;

		// Token: 0x040006F0 RID: 1776
		public string GroupName;

		// Token: 0x040006F1 RID: 1777
		public string MemberRoleId;

		// Token: 0x040006F2 RID: 1778
		public int ProfileVersion;

		// Token: 0x040006F3 RID: 1779
		public Dictionary<string, string> Roles;
	}
}
