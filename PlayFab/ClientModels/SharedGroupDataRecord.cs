using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002E4 RID: 740
	[Serializable]
	public class SharedGroupDataRecord : PlayFabBaseModel
	{
		// Token: 0x04000EF5 RID: 3829
		public DateTime LastUpdated;

		// Token: 0x04000EF6 RID: 3830
		public string LastUpdatedBy;

		// Token: 0x04000EF7 RID: 3831
		public UserDataPermission? Permission;

		// Token: 0x04000EF8 RID: 3832
		public string Value;
	}
}
