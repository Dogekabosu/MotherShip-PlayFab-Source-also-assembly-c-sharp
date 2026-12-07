using System;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x0200013F RID: 319
	[Serializable]
	public class GroupInvitation : PlayFabBaseModel
	{
		// Token: 0x04000712 RID: 1810
		public DateTime Expires;

		// Token: 0x04000713 RID: 1811
		public EntityKey Group;

		// Token: 0x04000714 RID: 1812
		public EntityWithLineage InvitedByEntity;

		// Token: 0x04000715 RID: 1813
		public EntityWithLineage InvitedEntity;

		// Token: 0x04000716 RID: 1814
		public string RoleId;
	}
}
