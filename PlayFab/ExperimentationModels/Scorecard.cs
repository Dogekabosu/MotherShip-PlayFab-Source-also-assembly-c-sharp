using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ExperimentationModels
{
	// Token: 0x0200016B RID: 363
	[Serializable]
	public class Scorecard : PlayFabBaseModel
	{
		// Token: 0x0400078C RID: 1932
		public string DateGenerated;

		// Token: 0x0400078D RID: 1933
		public string Duration;

		// Token: 0x0400078E RID: 1934
		public double EventsProcessed;

		// Token: 0x0400078F RID: 1935
		public string ExperimentId;

		// Token: 0x04000790 RID: 1936
		public string ExperimentName;

		// Token: 0x04000791 RID: 1937
		public AnalysisTaskState? LatestJobStatus;

		// Token: 0x04000792 RID: 1938
		public bool SampleRatioMismatch;

		// Token: 0x04000793 RID: 1939
		public List<ScorecardDataRow> ScorecardDataRows;
	}
}
