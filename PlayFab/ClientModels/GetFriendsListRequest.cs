using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000221 RID: 545
	[Serializable]
	public class GetFriendsListRequest : PlayFabRequestCommon
	{
		// Token: 0x04000CA6 RID: 3238
		public bool? IncludeFacebookFriends;

		// Token: 0x04000CA7 RID: 3239
		public bool? IncludeSteamFriends;

		// Token: 0x04000CA8 RID: 3240
		public PlayerProfileViewConstraints ProfileConstraints;

		// Token: 0x04000CA9 RID: 3241
		public string XboxToken;
	}
}
