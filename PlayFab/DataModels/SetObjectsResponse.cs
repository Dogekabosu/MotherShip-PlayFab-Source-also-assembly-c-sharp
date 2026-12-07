using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x02000190 RID: 400
	[Serializable]
	public class SetObjectsResponse : PlayFabResultCommon
	{
		// Token: 0x04000809 RID: 2057
		public int ProfileVersion;

		// Token: 0x0400080A RID: 2058
		public List<SetObjectInfo> SetResults;
	}
}
