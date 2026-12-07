using System;

namespace PlayFab.SharedModels
{
	// Token: 0x02000050 RID: 80
	public class PlayFabResult<TResult> where TResult : PlayFabResultCommon
	{
		// Token: 0x04000424 RID: 1060
		public TResult Result;

		// Token: 0x04000425 RID: 1061
		public object CustomData;
	}
}
