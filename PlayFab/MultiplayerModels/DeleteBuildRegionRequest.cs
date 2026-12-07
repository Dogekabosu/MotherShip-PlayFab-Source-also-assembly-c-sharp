using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000A4 RID: 164
	[Serializable]
	public class DeleteBuildRegionRequest : PlayFabRequestCommon
	{
		// Token: 0x0400055F RID: 1375
		public string BuildId;

		// Token: 0x04000560 RID: 1376
		public string Region;
	}
}
