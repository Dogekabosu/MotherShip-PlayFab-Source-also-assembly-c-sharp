using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000327 RID: 807
	[Serializable]
	public class UpdateUserDataRequest : PlayFabRequestCommon
	{
		// Token: 0x04000F97 RID: 3991
		public Dictionary<string, string> Data;

		// Token: 0x04000F98 RID: 3992
		public List<string> KeysToRemove;

		// Token: 0x04000F99 RID: 3993
		public UserDataPermission? Permission;
	}
}
