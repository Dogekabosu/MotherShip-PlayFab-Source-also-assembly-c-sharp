using System;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x0200018E RID: 398
	[Serializable]
	public class SetObjectInfo : PlayFabBaseModel
	{
		// Token: 0x04000803 RID: 2051
		public string ObjectName;

		// Token: 0x04000804 RID: 2052
		public string OperationReason;

		// Token: 0x04000805 RID: 2053
		public OperationTypes? SetResult;
	}
}
