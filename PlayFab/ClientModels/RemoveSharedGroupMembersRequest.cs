using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002D3 RID: 723
	[Serializable]
	public class RemoveSharedGroupMembersRequest : PlayFabRequestCommon
	{
		// Token: 0x04000ED7 RID: 3799
		public List<string> PlayFabIds;

		// Token: 0x04000ED8 RID: 3800
		public string SharedGroupId;
	}
}
