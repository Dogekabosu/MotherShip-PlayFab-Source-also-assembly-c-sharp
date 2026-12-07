using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000097 RID: 151
	[Serializable]
	public class CreateRemoteUserRequest : PlayFabRequestCommon
	{
		// Token: 0x0400053F RID: 1343
		public string BuildId;

		// Token: 0x04000540 RID: 1344
		public DateTime? ExpirationTime;

		// Token: 0x04000541 RID: 1345
		public string Region;

		// Token: 0x04000542 RID: 1346
		public string Username;

		// Token: 0x04000543 RID: 1347
		public string VmId;
	}
}
