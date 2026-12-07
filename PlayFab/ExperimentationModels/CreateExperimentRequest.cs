using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ExperimentationModels
{
	// Token: 0x0200015C RID: 348
	[Serializable]
	public class CreateExperimentRequest : PlayFabRequestCommon
	{
		// Token: 0x0400075C RID: 1884
		public string Description;

		// Token: 0x0400075D RID: 1885
		public uint Duration;

		// Token: 0x0400075E RID: 1886
		public ExperimentType? ExperimentType;

		// Token: 0x0400075F RID: 1887
		public string Name;

		// Token: 0x04000760 RID: 1888
		public string SegmentId;

		// Token: 0x04000761 RID: 1889
		public DateTime StartDate;

		// Token: 0x04000762 RID: 1890
		public List<string> TitlePlayerAccountTestIds;

		// Token: 0x04000763 RID: 1891
		public List<Variant> Variants;
	}
}
