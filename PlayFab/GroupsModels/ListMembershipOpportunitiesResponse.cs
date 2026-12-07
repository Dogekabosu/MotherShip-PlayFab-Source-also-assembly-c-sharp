using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x0200014F RID: 335
	[Serializable]
	public class ListMembershipOpportunitiesResponse : PlayFabResultCommon
	{
		// Token: 0x04000733 RID: 1843
		public List<GroupApplication> Applications;

		// Token: 0x04000734 RID: 1844
		public List<GroupInvitation> Invitations;
	}
}
