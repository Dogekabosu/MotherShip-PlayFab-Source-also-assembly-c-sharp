using System;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000135 RID: 309
	[Serializable]
	public class DeleteGroupRequest : PlayFabRequestCommon
	{
		// Token: 0x040006FA RID: 1786
		public EntityKey Group;
	}
}
