using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200010E RID: 270
	[Serializable]
	public class Statistics : PlayFabBaseModel
	{
		// Token: 0x04000685 RID: 1669
		public double Average;

		// Token: 0x04000686 RID: 1670
		public double Percentile50;

		// Token: 0x04000687 RID: 1671
		public double Percentile90;

		// Token: 0x04000688 RID: 1672
		public double Percentile99;
	}
}
