using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000149 RID: 329
	[Serializable]
	public class ListGroupBlocksResponse : PlayFabResultCommon
	{
		// Token: 0x0400072D RID: 1837
		public List<GroupBlock> BlockedEntities;
	}
}
