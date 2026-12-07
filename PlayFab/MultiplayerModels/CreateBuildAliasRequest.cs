using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000090 RID: 144
	[Serializable]
	public class CreateBuildAliasRequest : PlayFabRequestCommon
	{
		// Token: 0x04000502 RID: 1282
		public string AliasName;

		// Token: 0x04000503 RID: 1283
		public List<BuildSelectionCriterion> BuildSelectionCriteria;
	}
}
