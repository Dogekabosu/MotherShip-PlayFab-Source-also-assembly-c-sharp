using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000C7 RID: 199
	[Serializable]
	public class GetRemoteLoginEndpointResponse : PlayFabResultCommon
	{
		// Token: 0x040005C5 RID: 1477
		public string IPV4Address;

		// Token: 0x040005C6 RID: 1478
		public int Port;
	}
}
