using System;
using PlayFab.SharedModels;

namespace PlayFab.InsightsModels
{
	// Token: 0x02000127 RID: 295
	[Serializable]
	public class InsightsPerformanceLevel : PlayFabBaseModel
	{
		// Token: 0x040006CE RID: 1742
		public int ActiveEventExports;

		// Token: 0x040006CF RID: 1743
		public int CacheSizeMB;

		// Token: 0x040006D0 RID: 1744
		public int Concurrency;

		// Token: 0x040006D1 RID: 1745
		public double CreditsPerMinute;

		// Token: 0x040006D2 RID: 1746
		public int EventsPerSecond;

		// Token: 0x040006D3 RID: 1747
		public int Level;

		// Token: 0x040006D4 RID: 1748
		public int MaxMemoryPerQueryMB;

		// Token: 0x040006D5 RID: 1749
		public int VirtualCpuCores;
	}
}
