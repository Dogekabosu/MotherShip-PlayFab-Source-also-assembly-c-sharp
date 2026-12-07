using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000295 RID: 661
	[Serializable]
	public class ListUsersCharactersResult : PlayFabResultCommon
	{
		// Token: 0x04000D8F RID: 3471
		public List<CharacterResult> Characters;
	}
}
