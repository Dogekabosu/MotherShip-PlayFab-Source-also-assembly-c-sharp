using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000206 RID: 518
	[Serializable]
	public class FriendInfo : PlayFabBaseModel
	{
		// Token: 0x04000C4B RID: 3147
		public UserFacebookInfo FacebookInfo;

		// Token: 0x04000C4C RID: 3148
		public string FriendPlayFabId;

		// Token: 0x04000C4D RID: 3149
		public UserGameCenterInfo GameCenterInfo;

		// Token: 0x04000C4E RID: 3150
		public PlayerProfileModel Profile;

		// Token: 0x04000C4F RID: 3151
		public UserPsnInfo PSNInfo;

		// Token: 0x04000C50 RID: 3152
		public UserSteamInfo SteamInfo;

		// Token: 0x04000C51 RID: 3153
		public List<string> Tags;

		// Token: 0x04000C52 RID: 3154
		public string TitleDisplayName;

		// Token: 0x04000C53 RID: 3155
		public string Username;

		// Token: 0x04000C54 RID: 3156
		public UserXboxInfo XboxInfo;
	}
}
