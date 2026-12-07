using System;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x0200013E RID: 318
	[Serializable]
	public class GroupBlock : PlayFabBaseModel
	{
		// Token: 0x04000710 RID: 1808
		public EntityWithLineage Entity;

		// Token: 0x04000711 RID: 1809
		public EntityKey Group;
	}
}
