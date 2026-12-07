using System;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x0200014C RID: 332
	[Serializable]
	public class ListGroupMembersRequest : PlayFabRequestCommon
	{
		// Token: 0x04000730 RID: 1840
		public EntityKey Group;
	}
}
