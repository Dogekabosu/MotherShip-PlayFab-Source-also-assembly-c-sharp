using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200011A RID: 282
	[Serializable]
	public class UpdateBuildRegionsRequest : PlayFabRequestCommon
	{
		// Token: 0x040006AE RID: 1710
		public string BuildId;

		// Token: 0x040006AF RID: 1711
		public List<BuildRegionParams> BuildRegions;
	}
}
