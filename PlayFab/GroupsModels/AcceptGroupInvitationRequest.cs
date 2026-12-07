using System;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x0200012B RID: 299
	[Serializable]
	public class AcceptGroupInvitationRequest : PlayFabRequestCommon
	{
		// Token: 0x040006DA RID: 1754
		public EntityKey Entity;

		// Token: 0x040006DB RID: 1755
		public EntityKey Group;
	}
}
