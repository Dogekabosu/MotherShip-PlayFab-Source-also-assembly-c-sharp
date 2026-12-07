using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000E8 RID: 232
	[Serializable]
	public class ListPartyQosServersResponse : PlayFabResultCommon
	{
		// Token: 0x0400060A RID: 1546
		public int PageSize;

		// Token: 0x0400060B RID: 1547
		public List<QosServer> QosServers;

		// Token: 0x0400060C RID: 1548
		public string SkipToken;
	}
}
