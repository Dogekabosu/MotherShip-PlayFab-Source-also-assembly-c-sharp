using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002C7 RID: 711
	[Serializable]
	public class RegionInfo : PlayFabBaseModel
	{
		// Token: 0x04000EB9 RID: 3769
		public bool Available;

		// Token: 0x04000EBA RID: 3770
		public string Name;

		// Token: 0x04000EBB RID: 3771
		public string PingUrl;

		// Token: 0x04000EBC RID: 3772
		public Region? Region;
	}
}
