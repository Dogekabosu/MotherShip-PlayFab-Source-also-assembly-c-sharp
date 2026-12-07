using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x0200019C RID: 412
	[Serializable]
	public class ExecuteFunctionResult : PlayFabResultCommon
	{
		// Token: 0x04000933 RID: 2355
		public FunctionExecutionError Error;

		// Token: 0x04000934 RID: 2356
		public int ExecutionTimeMilliseconds;

		// Token: 0x04000935 RID: 2357
		public string FunctionName;

		// Token: 0x04000936 RID: 2358
		public object FunctionResult;

		// Token: 0x04000937 RID: 2359
		public bool? FunctionResultTooLarge;
	}
}
