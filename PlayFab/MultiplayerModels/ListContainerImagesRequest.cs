using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000DD RID: 221
	[Serializable]
	public class ListContainerImagesRequest : PlayFabRequestCommon
	{
		// Token: 0x040005F7 RID: 1527
		public int? PageSize;

		// Token: 0x040005F8 RID: 1528
		public string SkipToken;
	}
}
