using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ProfilesModels
{
	// Token: 0x0200006E RID: 110
	[Serializable]
	public class SetGlobalPolicyRequest : PlayFabRequestCommon
	{
		// Token: 0x0400047F RID: 1151
		public List<EntityPermissionStatement> Permissions;
	}
}
