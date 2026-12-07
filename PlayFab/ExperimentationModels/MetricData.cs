using System;
using PlayFab.SharedModels;

namespace PlayFab.ExperimentationModels
{
	// Token: 0x0200016A RID: 362
	[Serializable]
	public class MetricData : PlayFabBaseModel
	{
		// Token: 0x0400077F RID: 1919
		public double ConfidenceIntervalEnd;

		// Token: 0x04000780 RID: 1920
		public double ConfidenceIntervalStart;

		// Token: 0x04000781 RID: 1921
		public float DeltaAbsoluteChange;

		// Token: 0x04000782 RID: 1922
		public float DeltaRelativeChange;

		// Token: 0x04000783 RID: 1923
		public string InternalName;

		// Token: 0x04000784 RID: 1924
		public string Movement;

		// Token: 0x04000785 RID: 1925
		public string Name;

		// Token: 0x04000786 RID: 1926
		public float PMove;

		// Token: 0x04000787 RID: 1927
		public float PValue;

		// Token: 0x04000788 RID: 1928
		public float PValueThreshold;

		// Token: 0x04000789 RID: 1929
		public string StatSigLevel;

		// Token: 0x0400078A RID: 1930
		public float StdDev;

		// Token: 0x0400078B RID: 1931
		public float Value;
	}
}
