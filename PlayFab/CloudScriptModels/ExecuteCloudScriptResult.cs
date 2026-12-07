using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x02000199 RID: 409
	[Serializable]
	public class ExecuteCloudScriptResult : PlayFabResultCommon
	{
		// Token: 0x0400091D RID: 2333
		public int APIRequestsIssued;

		// Token: 0x0400091E RID: 2334
		public ScriptExecutionError Error;

		// Token: 0x0400091F RID: 2335
		public double ExecutionTimeSeconds;

		// Token: 0x04000920 RID: 2336
		public string FunctionName;

		// Token: 0x04000921 RID: 2337
		public object FunctionResult;

		// Token: 0x04000922 RID: 2338
		public bool? FunctionResultTooLarge;

		// Token: 0x04000923 RID: 2339
		public int HttpRequestsIssued;

		// Token: 0x04000924 RID: 2340
		public List<LogStatement> Logs;

		// Token: 0x04000925 RID: 2341
		public bool? LogsTooLarge;

		// Token: 0x04000926 RID: 2342
		public uint MemoryConsumedBytes;

		// Token: 0x04000927 RID: 2343
		public double ProcessorTimeSeconds;

		// Token: 0x04000928 RID: 2344
		public int Revision;
	}
}
