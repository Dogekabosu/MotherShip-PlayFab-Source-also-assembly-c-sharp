using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x0200013C RID: 316
	[Serializable]
	public class GetGroupResponse : PlayFabResultCommon
	{
		// Token: 0x04000706 RID: 1798
		public string AdminRoleId;

		// Token: 0x04000707 RID: 1799
		public DateTime Created;

		// Token: 0x04000708 RID: 1800
		public EntityKey Group;

		// Token: 0x04000709 RID: 1801
		public string GroupName;

		// Token: 0x0400070A RID: 1802
		public string MemberRoleId;

		// Token: 0x0400070B RID: 1803
		public int ProfileVersion;

		// Token: 0x0400070C RID: 1804
		public Dictionary<string, string> Roles;
	}
}
