using System;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000142 RID: 322
	[Serializable]
	public class InviteToGroupRequest : PlayFabRequestCommon
	{
		// Token: 0x0400071D RID: 1821
		public bool? AutoAcceptOutstandingApplication;

		// Token: 0x0400071E RID: 1822
		public EntityKey Entity;

		// Token: 0x0400071F RID: 1823
		public EntityKey Group;

		// Token: 0x04000720 RID: 1824
		public string RoleId;
	}
}
