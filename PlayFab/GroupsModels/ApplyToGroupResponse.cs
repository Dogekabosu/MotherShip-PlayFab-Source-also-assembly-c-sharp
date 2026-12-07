using System;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x0200012E RID: 302
	[Serializable]
	public class ApplyToGroupResponse : PlayFabResultCommon
	{
		// Token: 0x040006E2 RID: 1762
		public EntityWithLineage Entity;

		// Token: 0x040006E3 RID: 1763
		public DateTime Expires;

		// Token: 0x040006E4 RID: 1764
		public EntityKey Group;
	}
}
