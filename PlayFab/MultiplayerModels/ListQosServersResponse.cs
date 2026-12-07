using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000EC RID: 236
	[Serializable]
	public class ListQosServersResponse : PlayFabResultCommon
	{
		// Token: 0x04000610 RID: 1552
		public int PageSize;

		// Token: 0x04000611 RID: 1553
		public List<QosServer> QosServers;

		// Token: 0x04000612 RID: 1554
		public string SkipToken;
	}
}
