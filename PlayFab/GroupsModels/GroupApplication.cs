using System;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x0200013D RID: 317
	[Serializable]
	public class GroupApplication : PlayFabBaseModel
	{
		// Token: 0x0400070D RID: 1805
		public EntityWithLineage Entity;

		// Token: 0x0400070E RID: 1806
		public DateTime Expires;

		// Token: 0x0400070F RID: 1807
		public EntityKey Group;
	}
}
