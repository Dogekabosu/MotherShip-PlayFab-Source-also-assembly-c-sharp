using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000F9 RID: 249
	[Serializable]
	public class MultiplayerServerSummary : PlayFabBaseModel
	{
		// Token: 0x04000641 RID: 1601
		public List<ConnectedPlayer> ConnectedPlayers;

		// Token: 0x04000642 RID: 1602
		public DateTime? LastStateTransitionTime;

		// Token: 0x04000643 RID: 1603
		public string Region;

		// Token: 0x04000644 RID: 1604
		public string ServerId;

		// Token: 0x04000645 RID: 1605
		public string SessionId;

		// Token: 0x04000646 RID: 1606
		public string State;

		// Token: 0x04000647 RID: 1607
		public string VmId;
	}
}
