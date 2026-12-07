using System;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000144 RID: 324
	[Serializable]
	public class IsMemberRequest : PlayFabRequestCommon
	{
		// Token: 0x04000726 RID: 1830
		public EntityKey Entity;

		// Token: 0x04000727 RID: 1831
		public EntityKey Group;

		// Token: 0x04000728 RID: 1832
		public string RoleId;
	}
}
