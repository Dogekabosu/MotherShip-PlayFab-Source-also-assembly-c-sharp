using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000C6 RID: 198
	[Serializable]
	public class GetRemoteLoginEndpointRequest : PlayFabRequestCommon
	{
		// Token: 0x040005C2 RID: 1474
		public string BuildId;

		// Token: 0x040005C3 RID: 1475
		public string Region;

		// Token: 0x040005C4 RID: 1476
		public string VmId;
	}
}
