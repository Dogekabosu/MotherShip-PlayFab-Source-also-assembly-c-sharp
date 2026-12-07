using System;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x0200012D RID: 301
	[Serializable]
	public class ApplyToGroupRequest : PlayFabRequestCommon
	{
		// Token: 0x040006DF RID: 1759
		public bool? AutoAcceptOutstandingInvite;

		// Token: 0x040006E0 RID: 1760
		public EntityKey Entity;

		// Token: 0x040006E1 RID: 1761
		public EntityKey Group;
	}
}
