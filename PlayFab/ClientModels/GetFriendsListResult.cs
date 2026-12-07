using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000222 RID: 546
	[Serializable]
	public class GetFriendsListResult : PlayFabResultCommon
	{
		// Token: 0x04000CAA RID: 3242
		public List<FriendInfo> Friends;
	}
}
