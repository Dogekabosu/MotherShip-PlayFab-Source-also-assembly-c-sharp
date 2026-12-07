using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002ED RID: 749
	[Serializable]
	public class StatisticValue : PlayFabBaseModel
	{
		// Token: 0x04000F1E RID: 3870
		public string StatisticName;

		// Token: 0x04000F1F RID: 3871
		public int Value;

		// Token: 0x04000F20 RID: 3872
		public uint Version;
	}
}
