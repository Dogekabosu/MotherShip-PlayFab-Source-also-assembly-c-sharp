using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x0200013A RID: 314
	[Serializable]
	public class EntityWithLineage : PlayFabBaseModel
	{
		// Token: 0x04000702 RID: 1794
		public EntityKey Key;

		// Token: 0x04000703 RID: 1795
		public Dictionary<string, EntityKey> Lineage;
	}
}
