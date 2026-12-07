using System;
using PlayFab.SharedModels;

namespace PlayFab.ProfilesModels
{
	// Token: 0x02000063 RID: 99
	[Serializable]
	public class GetEntityProfileRequest : PlayFabRequestCommon
	{
		// Token: 0x0400046C RID: 1132
		public bool? DataAsObject;

		// Token: 0x0400046D RID: 1133
		public EntityKey Entity;
	}
}
