using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ProfilesModels
{
	// Token: 0x0200006D RID: 109
	[Serializable]
	public class SetEntityProfilePolicyResponse : PlayFabResultCommon
	{
		// Token: 0x0400047E RID: 1150
		public List<EntityPermissionStatement> Permissions;
	}
}
