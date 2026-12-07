using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ProfilesModels
{
	// Token: 0x0200006A RID: 106
	[Serializable]
	public class GetTitlePlayersFromMasterPlayerAccountIdsResponse : PlayFabResultCommon
	{
		// Token: 0x04000475 RID: 1141
		public string TitleId;

		// Token: 0x04000476 RID: 1142
		public Dictionary<string, EntityKey> TitlePlayerAccounts;
	}
}
