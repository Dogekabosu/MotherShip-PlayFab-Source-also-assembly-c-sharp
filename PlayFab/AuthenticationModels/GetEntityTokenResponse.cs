using System;
using PlayFab.SharedModels;

namespace PlayFab.AuthenticationModels
{
	// Token: 0x02000357 RID: 855
	[Serializable]
	public class GetEntityTokenResponse : PlayFabResultCommon
	{
		// Token: 0x0400126F RID: 4719
		public EntityKey Entity;

		// Token: 0x04001270 RID: 4720
		public string EntityToken;

		// Token: 0x04001271 RID: 4721
		public DateTime? TokenExpiration;
	}
}
