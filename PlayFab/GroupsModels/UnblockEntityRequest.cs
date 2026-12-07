using System;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000156 RID: 342
	[Serializable]
	public class UnblockEntityRequest : PlayFabRequestCommon
	{
		// Token: 0x04000743 RID: 1859
		public EntityKey Entity;

		// Token: 0x04000744 RID: 1860
		public EntityKey Group;
	}
}
