using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000233 RID: 563
	[Serializable]
	public class GetPlayerProfileRequest : PlayFabRequestCommon
	{
		// Token: 0x04000CE8 RID: 3304
		public string PlayFabId;

		// Token: 0x04000CE9 RID: 3305
		public PlayerProfileViewConstraints ProfileConstraints;
	}
}
