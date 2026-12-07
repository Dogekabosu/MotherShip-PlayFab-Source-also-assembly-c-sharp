using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000118 RID: 280
	[Serializable]
	public class UpdateBuildAliasRequest : PlayFabRequestCommon
	{
		// Token: 0x040006A9 RID: 1705
		public string AliasId;

		// Token: 0x040006AA RID: 1706
		public string AliasName;

		// Token: 0x040006AB RID: 1707
		public List<BuildSelectionCriterion> BuildSelectionCriteria;
	}
}
