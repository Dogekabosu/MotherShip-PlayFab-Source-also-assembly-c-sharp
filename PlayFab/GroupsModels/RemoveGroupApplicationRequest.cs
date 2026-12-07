using System;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000153 RID: 339
	[Serializable]
	public class RemoveGroupApplicationRequest : PlayFabRequestCommon
	{
		// Token: 0x0400073C RID: 1852
		public EntityKey Entity;

		// Token: 0x0400073D RID: 1853
		public EntityKey Group;
	}
}
