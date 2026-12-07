using System;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000154 RID: 340
	[Serializable]
	public class RemoveGroupInvitationRequest : PlayFabRequestCommon
	{
		// Token: 0x0400073E RID: 1854
		public EntityKey Entity;

		// Token: 0x0400073F RID: 1855
		public EntityKey Group;
	}
}
