using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ExperimentationModels
{
	// Token: 0x02000170 RID: 368
	[Serializable]
	public class UpdateExperimentRequest : PlayFabRequestCommon
	{
		// Token: 0x0400079C RID: 1948
		public string Description;

		// Token: 0x0400079D RID: 1949
		public uint Duration;

		// Token: 0x0400079E RID: 1950
		public ExperimentType? ExperimentType;

		// Token: 0x0400079F RID: 1951
		public string Id;

		// Token: 0x040007A0 RID: 1952
		public string Name;

		// Token: 0x040007A1 RID: 1953
		public string SegmentId;

		// Token: 0x040007A2 RID: 1954
		public DateTime StartDate;

		// Token: 0x040007A3 RID: 1955
		public List<string> TitlePlayerAccountTestIds;

		// Token: 0x040007A4 RID: 1956
		public List<Variant> Variants;
	}
}
