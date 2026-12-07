using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ProfilesModels
{
	// Token: 0x0200006C RID: 108
	[Serializable]
	public class SetEntityProfilePolicyRequest : PlayFabRequestCommon
	{
		// Token: 0x0400047C RID: 1148
		public EntityKey Entity;

		// Token: 0x0400047D RID: 1149
		public List<EntityPermissionStatement> Statements;
	}
}
