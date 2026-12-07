using System;
using PlayFab.SharedModels;

namespace PlayFab.AuthenticationModels
{
	// Token: 0x0200035A RID: 858
	[Serializable]
	public class ValidateEntityTokenResponse : PlayFabResultCommon
	{
		// Token: 0x04001289 RID: 4745
		public EntityKey Entity;

		// Token: 0x0400128A RID: 4746
		public LoginIdentityProvider? IdentityProvider;

		// Token: 0x0400128B RID: 4747
		public EntityLineage Lineage;
	}
}
