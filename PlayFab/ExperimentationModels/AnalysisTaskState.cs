using System;

namespace PlayFab.ExperimentationModels
{
	// Token: 0x0200015B RID: 347
	public enum AnalysisTaskState
	{
		// Token: 0x04000755 RID: 1877
		Waiting,
		// Token: 0x04000756 RID: 1878
		ReadyForSubmission,
		// Token: 0x04000757 RID: 1879
		SubmittingToPipeline,
		// Token: 0x04000758 RID: 1880
		Running,
		// Token: 0x04000759 RID: 1881
		Completed,
		// Token: 0x0400075A RID: 1882
		Failed,
		// Token: 0x0400075B RID: 1883
		Canceled
	}
}
