using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200010D RID: 269
	[Serializable]
	public class ShutdownMultiplayerServerRequest : PlayFabRequestCommon
	{
		// Token: 0x04000682 RID: 1666
		public string BuildId;

		// Token: 0x04000683 RID: 1667
		public string Region;

		// Token: 0x04000684 RID: 1668
		public string SessionId;
	}
}
