using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ProfilesModels
{
	// Token: 0x02000065 RID: 101
	[Serializable]
	public class GetEntityProfilesRequest : PlayFabRequestCommon
	{
		// Token: 0x0400046F RID: 1135
		public bool? DataAsObject;

		// Token: 0x04000470 RID: 1136
		public List<EntityKey> Entities;
	}
}
