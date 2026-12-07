using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000208 RID: 520
	[Serializable]
	public class GameInfo : PlayFabBaseModel
	{
		// Token: 0x04000C57 RID: 3159
		public string BuildVersion;

		// Token: 0x04000C58 RID: 3160
		public string GameMode;

		// Token: 0x04000C59 RID: 3161
		public string GameServerData;

		// Token: 0x04000C5A RID: 3162
		public GameInstanceState? GameServerStateEnum;

		// Token: 0x04000C5B RID: 3163
		public DateTime? LastHeartbeat;

		// Token: 0x04000C5C RID: 3164
		public string LobbyID;

		// Token: 0x04000C5D RID: 3165
		public int? MaxPlayers;

		// Token: 0x04000C5E RID: 3166
		public List<string> PlayerUserIds;

		// Token: 0x04000C5F RID: 3167
		public Region? Region;

		// Token: 0x04000C60 RID: 3168
		public uint RunTime;

		// Token: 0x04000C61 RID: 3169
		public string ServerIPV4Address;

		// Token: 0x04000C62 RID: 3170
		public string ServerIPV6Address;

		// Token: 0x04000C63 RID: 3171
		public int? ServerPort;

		// Token: 0x04000C64 RID: 3172
		public string ServerPublicDNSName;

		// Token: 0x04000C65 RID: 3173
		public string StatisticName;

		// Token: 0x04000C66 RID: 3174
		public Dictionary<string, string> Tags;
	}
}
