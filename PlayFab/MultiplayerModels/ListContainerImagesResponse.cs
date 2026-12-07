using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000DE RID: 222
	[Serializable]
	public class ListContainerImagesResponse : PlayFabResultCommon
	{
		// Token: 0x040005F9 RID: 1529
		public List<string> Images;

		// Token: 0x040005FA RID: 1530
		public int PageSize;

		// Token: 0x040005FB RID: 1531
		public string SkipToken;
	}
}
