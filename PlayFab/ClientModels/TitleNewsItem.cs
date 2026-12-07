using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002F6 RID: 758
	[Serializable]
	public class TitleNewsItem : PlayFabBaseModel
	{
		// Token: 0x04000F44 RID: 3908
		public string Body;

		// Token: 0x04000F45 RID: 3909
		public string NewsId;

		// Token: 0x04000F46 RID: 3910
		public DateTime Timestamp;

		// Token: 0x04000F47 RID: 3911
		public string Title;
	}
}
