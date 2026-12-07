using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200008F RID: 143
	[Serializable]
	public class CoreCapacity : PlayFabBaseModel
	{
		// Token: 0x040004FE RID: 1278
		public int Available;

		// Token: 0x040004FF RID: 1279
		public string Region;

		// Token: 0x04000500 RID: 1280
		public int Total;

		// Token: 0x04000501 RID: 1281
		public AzureVmFamily? VmFamily;
	}
}
