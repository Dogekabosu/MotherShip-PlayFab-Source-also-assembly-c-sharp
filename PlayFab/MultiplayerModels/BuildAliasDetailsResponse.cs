using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200007B RID: 123
	[Serializable]
	public class BuildAliasDetailsResponse : PlayFabResultCommon
	{
		// Token: 0x040004CF RID: 1231
		public string AliasId;

		// Token: 0x040004D0 RID: 1232
		public string AliasName;

		// Token: 0x040004D1 RID: 1233
		public List<BuildSelectionCriterion> BuildSelectionCriteria;

		// Token: 0x040004D2 RID: 1234
		public int PageSize;

		// Token: 0x040004D3 RID: 1235
		public string SkipToken;
	}
}
