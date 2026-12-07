using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ExperimentationModels
{
	// Token: 0x0200016C RID: 364
	[Serializable]
	public class ScorecardDataRow : PlayFabBaseModel
	{
		// Token: 0x04000794 RID: 1940
		public bool IsControl;

		// Token: 0x04000795 RID: 1941
		public Dictionary<string, MetricData> MetricDataRows;

		// Token: 0x04000796 RID: 1942
		public uint PlayerCount;

		// Token: 0x04000797 RID: 1943
		public string VariantName;
	}
}
