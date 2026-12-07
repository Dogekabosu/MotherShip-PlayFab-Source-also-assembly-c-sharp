using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000C0 RID: 192
	[Serializable]
	public class GetMultiplayerServerDetailsResponse : PlayFabResultCommon
	{
		// Token: 0x040005B2 RID: 1458
		public List<ConnectedPlayer> ConnectedPlayers;

		// Token: 0x040005B3 RID: 1459
		public string FQDN;

		// Token: 0x040005B4 RID: 1460
		public string IPV4Address;

		// Token: 0x040005B5 RID: 1461
		public DateTime? LastStateTransitionTime;

		// Token: 0x040005B6 RID: 1462
		public List<Port> Ports;

		// Token: 0x040005B7 RID: 1463
		public string Region;

		// Token: 0x040005B8 RID: 1464
		public string ServerId;

		// Token: 0x040005B9 RID: 1465
		public string SessionId;

		// Token: 0x040005BA RID: 1466
		public string State;

		// Token: 0x040005BB RID: 1467
		public string VmId;
	}
}
