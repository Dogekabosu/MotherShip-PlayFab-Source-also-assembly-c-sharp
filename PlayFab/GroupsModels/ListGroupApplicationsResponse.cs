using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000147 RID: 327
	[Serializable]
	public class ListGroupApplicationsResponse : PlayFabResultCommon
	{
		// Token: 0x0400072B RID: 1835
		public List<GroupApplication> Applications;
	}
}
