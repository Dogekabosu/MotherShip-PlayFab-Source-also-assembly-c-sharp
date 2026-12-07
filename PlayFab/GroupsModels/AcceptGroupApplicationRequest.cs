using System;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x0200012A RID: 298
	[Serializable]
	public class AcceptGroupApplicationRequest : PlayFabRequestCommon
	{
		// Token: 0x040006D8 RID: 1752
		public EntityKey Entity;

		// Token: 0x040006D9 RID: 1753
		public EntityKey Group;
	}
}
