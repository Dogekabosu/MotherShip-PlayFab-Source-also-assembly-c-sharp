using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ProfilesModels
{
	// Token: 0x02000066 RID: 102
	[Serializable]
	public class GetEntityProfilesResponse : PlayFabResultCommon
	{
		// Token: 0x04000471 RID: 1137
		public List<EntityProfileBody> Profiles;
	}
}
