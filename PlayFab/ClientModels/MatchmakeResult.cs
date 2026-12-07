using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002AE RID: 686
	[Serializable]
	public class MatchmakeResult : PlayFabResultCommon
	{
		// Token: 0x04000E36 RID: 3638
		public string Expires;

		// Token: 0x04000E37 RID: 3639
		public string LobbyID;

		// Token: 0x04000E38 RID: 3640
		public int? PollWaitTimeMS;

		// Token: 0x04000E39 RID: 3641
		public string ServerIPV4Address;

		// Token: 0x04000E3A RID: 3642
		public string ServerIPV6Address;

		// Token: 0x04000E3B RID: 3643
		public int? ServerPort;

		// Token: 0x04000E3C RID: 3644
		public string ServerPublicDNSName;

		// Token: 0x04000E3D RID: 3645
		public MatchmakeStatus? Status;

		// Token: 0x04000E3E RID: 3646
		public string Ticket;
	}
}
