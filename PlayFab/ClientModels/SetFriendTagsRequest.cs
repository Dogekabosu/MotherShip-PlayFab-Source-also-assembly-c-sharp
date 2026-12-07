using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002E0 RID: 736
	[Serializable]
	public class SetFriendTagsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000EF1 RID: 3825
		public string FriendPlayFabId;

		// Token: 0x04000EF2 RID: 3826
		public List<string> Tags;
	}
}
