using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200033F RID: 831
	[Serializable]
	public class UserTitleInfo : PlayFabBaseModel
	{
		// Token: 0x04000FF1 RID: 4081
		public string AvatarUrl;

		// Token: 0x04000FF2 RID: 4082
		public DateTime Created;

		// Token: 0x04000FF3 RID: 4083
		public string DisplayName;

		// Token: 0x04000FF4 RID: 4084
		public DateTime? FirstLogin;

		// Token: 0x04000FF5 RID: 4085
		public bool? isBanned;

		// Token: 0x04000FF6 RID: 4086
		public DateTime? LastLogin;

		// Token: 0x04000FF7 RID: 4087
		public UserOrigination? Origination;

		// Token: 0x04000FF8 RID: 4088
		public EntityKey TitlePlayerAccount;
	}
}
