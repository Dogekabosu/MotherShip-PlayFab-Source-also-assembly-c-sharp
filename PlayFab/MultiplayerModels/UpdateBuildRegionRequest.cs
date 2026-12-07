using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000119 RID: 281
	[Serializable]
	public class UpdateBuildRegionRequest : PlayFabRequestCommon
	{
		// Token: 0x040006AC RID: 1708
		public string BuildId;

		// Token: 0x040006AD RID: 1709
		public BuildRegionParams BuildRegion;
	}
}
