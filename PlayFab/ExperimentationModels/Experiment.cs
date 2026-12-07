using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ExperimentationModels
{
	// Token: 0x02000161 RID: 353
	[Serializable]
	public class Experiment : PlayFabBaseModel
	{
		// Token: 0x04000768 RID: 1896
		public string Description;

		// Token: 0x04000769 RID: 1897
		public uint Duration;

		// Token: 0x0400076A RID: 1898
		public ExperimentType? ExperimentType;

		// Token: 0x0400076B RID: 1899
		public string Id;

		// Token: 0x0400076C RID: 1900
		public string Name;

		// Token: 0x0400076D RID: 1901
		public string SegmentId;

		// Token: 0x0400076E RID: 1902
		public DateTime StartDate;

		// Token: 0x0400076F RID: 1903
		public ExperimentState? State;

		// Token: 0x04000770 RID: 1904
		public List<string> TitlePlayerAccountTestIds;

		// Token: 0x04000771 RID: 1905
		public List<Variant> Variants;
	}
}
