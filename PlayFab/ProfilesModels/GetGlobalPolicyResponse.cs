using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ProfilesModels
{
	// Token: 0x02000068 RID: 104
	[Serializable]
	public class GetGlobalPolicyResponse : PlayFabResultCommon
	{
		// Token: 0x04000472 RID: 1138
		public List<EntityPermissionStatement> Permissions;
	}
}
