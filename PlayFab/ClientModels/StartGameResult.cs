using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002E7 RID: 743
	[Serializable]
	public class StartGameResult : PlayFabResultCommon
	{
		// Token: 0x04000F07 RID: 3847
		public string Expires;

		// Token: 0x04000F08 RID: 3848
		public string LobbyID;

		// Token: 0x04000F09 RID: 3849
		public string Password;

		// Token: 0x04000F0A RID: 3850
		public string ServerIPV4Address;

		// Token: 0x04000F0B RID: 3851
		public string ServerIPV6Address;

		// Token: 0x04000F0C RID: 3852
		public int? ServerPort;

		// Token: 0x04000F0D RID: 3853
		public string ServerPublicDNSName;

		// Token: 0x04000F0E RID: 3854
		public string Ticket;
	}
}
