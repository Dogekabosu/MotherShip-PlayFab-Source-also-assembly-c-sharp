using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000325 RID: 805
	[Serializable]
	public class UpdateSharedGroupDataRequest : PlayFabRequestCommon
	{
		// Token: 0x04000F93 RID: 3987
		public Dictionary<string, string> Data;

		// Token: 0x04000F94 RID: 3988
		public List<string> KeysToRemove;

		// Token: 0x04000F95 RID: 3989
		public UserDataPermission? Permission;

		// Token: 0x04000F96 RID: 3990
		public string SharedGroupId;
	}
}
