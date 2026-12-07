using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000211 RID: 529
	[Serializable]
	public class GetAdPlacementsResult : PlayFabResultCommon
	{
		// Token: 0x04000C78 RID: 3192
		public List<AdPlacementDetails> AdPlacements;
	}
}
