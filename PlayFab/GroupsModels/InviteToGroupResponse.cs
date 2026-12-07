using System;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000143 RID: 323
	[Serializable]
	public class InviteToGroupResponse : PlayFabResultCommon
	{
		// Token: 0x04000721 RID: 1825
		public DateTime Expires;

		// Token: 0x04000722 RID: 1826
		public EntityKey Group;

		// Token: 0x04000723 RID: 1827
		public EntityWithLineage InvitedByEntity;

		// Token: 0x04000724 RID: 1828
		public EntityWithLineage InvitedEntity;

		// Token: 0x04000725 RID: 1829
		public string RoleId;
	}
}
