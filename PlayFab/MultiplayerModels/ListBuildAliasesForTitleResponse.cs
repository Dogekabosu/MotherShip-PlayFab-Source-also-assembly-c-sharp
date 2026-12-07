using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000D8 RID: 216
	[Serializable]
	public class ListBuildAliasesForTitleResponse : PlayFabResultCommon
	{
		// Token: 0x040005EC RID: 1516
		public List<BuildAliasDetailsResponse> BuildAliases;
	}
}
