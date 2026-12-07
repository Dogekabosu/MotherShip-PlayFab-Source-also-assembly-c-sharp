using System;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x0200012F RID: 303
	[Serializable]
	public class BlockEntityRequest : PlayFabRequestCommon
	{
		// Token: 0x040006E5 RID: 1765
		public EntityKey Entity;

		// Token: 0x040006E6 RID: 1766
		public EntityKey Group;
	}
}
