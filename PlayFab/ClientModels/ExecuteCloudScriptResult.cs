using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000203 RID: 515
	[Serializable]
	public class ExecuteCloudScriptResult : PlayFabResultCommon
	{
		// Token: 0x04000C3B RID: 3131
		public int APIRequestsIssued;

		// Token: 0x04000C3C RID: 3132
		public ScriptExecutionError Error;

		// Token: 0x04000C3D RID: 3133
		public double ExecutionTimeSeconds;

		// Token: 0x04000C3E RID: 3134
		public string FunctionName;

		// Token: 0x04000C3F RID: 3135
		public object FunctionResult;

		// Token: 0x04000C40 RID: 3136
		public bool? FunctionResultTooLarge;

		// Token: 0x04000C41 RID: 3137
		public int HttpRequestsIssued;

		// Token: 0x04000C42 RID: 3138
		public List<LogStatement> Logs;

		// Token: 0x04000C43 RID: 3139
		public bool? LogsTooLarge;

		// Token: 0x04000C44 RID: 3140
		public uint MemoryConsumedBytes;

		// Token: 0x04000C45 RID: 3141
		public double ProcessorTimeSeconds;

		// Token: 0x04000C46 RID: 3142
		public int Revision;
	}
}
