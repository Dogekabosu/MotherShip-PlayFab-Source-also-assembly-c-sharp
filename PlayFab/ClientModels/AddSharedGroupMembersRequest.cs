using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020001D3 RID: 467
	[Serializable]
	public class AddSharedGroupMembersRequest : PlayFabRequestCommon
	{
		// Token: 0x04000A15 RID: 2581
		public List<string> PlayFabIds;

		// Token: 0x04000A16 RID: 2582
		public string SharedGroupId;
	}
}
