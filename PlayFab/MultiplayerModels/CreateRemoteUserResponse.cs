using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000098 RID: 152
	[Serializable]
	public class CreateRemoteUserResponse : PlayFabResultCommon
	{
		// Token: 0x04000544 RID: 1348
		public DateTime? ExpirationTime;

		// Token: 0x04000545 RID: 1349
		public string Password;

		// Token: 0x04000546 RID: 1350
		public string Username;
	}
}
