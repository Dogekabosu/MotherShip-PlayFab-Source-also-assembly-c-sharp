using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000117 RID: 279
	[Serializable]
	public class UntagContainerImageRequest : PlayFabRequestCommon
	{
		// Token: 0x040006A7 RID: 1703
		public string ImageName;

		// Token: 0x040006A8 RID: 1704
		public string Tag;
	}
}
