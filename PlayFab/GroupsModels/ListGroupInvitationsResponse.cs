using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x0200014B RID: 331
	[Serializable]
	public class ListGroupInvitationsResponse : PlayFabResultCommon
	{
		// Token: 0x0400072F RID: 1839
		public List<GroupInvitation> Invitations;
	}
}
