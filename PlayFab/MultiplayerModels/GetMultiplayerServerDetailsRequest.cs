using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000BF RID: 191
	[Serializable]
	public class GetMultiplayerServerDetailsRequest : PlayFabRequestCommon
	{
		// Token: 0x040005AF RID: 1455
		public string BuildId;

		// Token: 0x040005B0 RID: 1456
		public string Region;

		// Token: 0x040005B1 RID: 1457
		public string SessionId;
	}
}
