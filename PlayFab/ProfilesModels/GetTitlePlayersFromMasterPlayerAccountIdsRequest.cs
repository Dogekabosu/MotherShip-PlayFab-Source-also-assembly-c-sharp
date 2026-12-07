using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ProfilesModels
{
	// Token: 0x02000069 RID: 105
	[Serializable]
	public class GetTitlePlayersFromMasterPlayerAccountIdsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000473 RID: 1139
		public List<string> MasterPlayerAccountIds;

		// Token: 0x04000474 RID: 1140
		public string TitleId;
	}
}
