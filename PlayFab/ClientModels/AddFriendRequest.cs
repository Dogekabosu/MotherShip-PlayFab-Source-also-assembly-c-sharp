using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020001CD RID: 461
	[Serializable]
	public class AddFriendRequest : PlayFabRequestCommon
	{
		// Token: 0x04000A0E RID: 2574
		public string FriendEmail;

		// Token: 0x04000A0F RID: 2575
		public string FriendPlayFabId;

		// Token: 0x04000A10 RID: 2576
		public string FriendTitleDisplayName;

		// Token: 0x04000A11 RID: 2577
		public string FriendUsername;
	}
}
