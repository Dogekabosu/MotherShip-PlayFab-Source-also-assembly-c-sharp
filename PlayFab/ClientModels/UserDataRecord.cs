using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000330 RID: 816
	[Serializable]
	public class UserDataRecord : PlayFabBaseModel
	{
		// Token: 0x04000FB9 RID: 4025
		public DateTime LastUpdated;

		// Token: 0x04000FBA RID: 4026
		public UserDataPermission? Permission;

		// Token: 0x04000FBB RID: 4027
		public string Value;
	}
}
