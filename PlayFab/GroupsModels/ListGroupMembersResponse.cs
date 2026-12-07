using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x0200014D RID: 333
	[Serializable]
	public class ListGroupMembersResponse : PlayFabResultCommon
	{
		// Token: 0x04000731 RID: 1841
		public List<EntityMemberRole> Members;
	}
}
