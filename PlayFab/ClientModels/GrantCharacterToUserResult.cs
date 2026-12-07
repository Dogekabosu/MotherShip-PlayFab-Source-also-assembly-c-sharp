using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000270 RID: 624
	[Serializable]
	public class GrantCharacterToUserResult : PlayFabResultCommon
	{
		// Token: 0x04000D42 RID: 3394
		public string CharacterId;

		// Token: 0x04000D43 RID: 3395
		public string CharacterType;

		// Token: 0x04000D44 RID: 3396
		public bool Result;
	}
}
