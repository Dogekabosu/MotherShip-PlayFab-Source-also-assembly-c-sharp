using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002EC RID: 748
	[Serializable]
	public class StatisticUpdate : PlayFabBaseModel
	{
		// Token: 0x04000F1B RID: 3867
		public string StatisticName;

		// Token: 0x04000F1C RID: 3868
		public int Value;

		// Token: 0x04000F1D RID: 3869
		public uint? Version;
	}
}
