using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000EA RID: 234
	[Serializable]
	public class ListQosServersForTitleResponse : PlayFabResultCommon
	{
		// Token: 0x0400060D RID: 1549
		public int PageSize;

		// Token: 0x0400060E RID: 1550
		public List<QosServer> QosServers;

		// Token: 0x0400060F RID: 1551
		public string SkipToken;
	}
}
