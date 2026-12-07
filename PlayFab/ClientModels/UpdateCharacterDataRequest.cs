using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200031F RID: 799
	[Serializable]
	public class UpdateCharacterDataRequest : PlayFabRequestCommon
	{
		// Token: 0x04000F8B RID: 3979
		public string CharacterId;

		// Token: 0x04000F8C RID: 3980
		public Dictionary<string, string> Data;

		// Token: 0x04000F8D RID: 3981
		public List<string> KeysToRemove;

		// Token: 0x04000F8E RID: 3982
		public UserDataPermission? Permission;
	}
}
