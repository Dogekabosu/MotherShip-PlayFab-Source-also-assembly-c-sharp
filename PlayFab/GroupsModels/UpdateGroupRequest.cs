using System;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000157 RID: 343
	[Serializable]
	public class UpdateGroupRequest : PlayFabRequestCommon
	{
		// Token: 0x04000745 RID: 1861
		public string AdminRoleId;

		// Token: 0x04000746 RID: 1862
		public int? ExpectedProfileVersion;

		// Token: 0x04000747 RID: 1863
		public EntityKey Group;

		// Token: 0x04000748 RID: 1864
		public string GroupName;

		// Token: 0x04000749 RID: 1865
		public string MemberRoleId;
	}
}
