using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000A8 RID: 168
	[Serializable]
	public class DeleteRemoteUserRequest : PlayFabRequestCommon
	{
		// Token: 0x04000564 RID: 1380
		public string BuildId;

		// Token: 0x04000565 RID: 1381
		public string Region;

		// Token: 0x04000566 RID: 1382
		public string Username;

		// Token: 0x04000567 RID: 1383
		public string VmId;
	}
}
