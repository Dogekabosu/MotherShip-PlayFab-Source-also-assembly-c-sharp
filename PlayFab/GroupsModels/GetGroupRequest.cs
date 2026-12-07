using System;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x0200013B RID: 315
	[Serializable]
	public class GetGroupRequest : PlayFabRequestCommon
	{
		// Token: 0x04000704 RID: 1796
		public EntityKey Group;

		// Token: 0x04000705 RID: 1797
		public string GroupName;
	}
}
