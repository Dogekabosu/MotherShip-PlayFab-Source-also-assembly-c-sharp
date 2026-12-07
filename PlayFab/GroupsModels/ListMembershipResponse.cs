using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000151 RID: 337
	[Serializable]
	public class ListMembershipResponse : PlayFabResultCommon
	{
		// Token: 0x04000736 RID: 1846
		public List<GroupWithRoles> Groups;
	}
}
