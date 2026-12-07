using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000105 RID: 261
	[Serializable]
	public class RequestMultiplayerServerResponse : PlayFabResultCommon
	{
		// Token: 0x04000665 RID: 1637
		public List<ConnectedPlayer> ConnectedPlayers;

		// Token: 0x04000666 RID: 1638
		public string FQDN;

		// Token: 0x04000667 RID: 1639
		public string IPV4Address;

		// Token: 0x04000668 RID: 1640
		public DateTime? LastStateTransitionTime;

		// Token: 0x04000669 RID: 1641
		public List<Port> Ports;

		// Token: 0x0400066A RID: 1642
		public string Region;

		// Token: 0x0400066B RID: 1643
		public string ServerId;

		// Token: 0x0400066C RID: 1644
		public string SessionId;

		// Token: 0x0400066D RID: 1645
		public string State;

		// Token: 0x0400066E RID: 1646
		public string VmId;
	}
}
