using System;
using PlayFab.SharedModels;

namespace PlayFab.AuthenticationModels
{
	// Token: 0x02000356 RID: 854
	[Serializable]
	public class GetEntityTokenRequest : PlayFabRequestCommon
	{
		// Token: 0x0400126E RID: 4718
		public EntityKey Entity;
	}
}
