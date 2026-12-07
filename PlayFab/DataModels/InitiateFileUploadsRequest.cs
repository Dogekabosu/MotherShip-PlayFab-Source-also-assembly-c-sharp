using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x02000189 RID: 393
	[Serializable]
	public class InitiateFileUploadsRequest : PlayFabRequestCommon
	{
		// Token: 0x040007F1 RID: 2033
		public EntityKey Entity;

		// Token: 0x040007F2 RID: 2034
		public List<string> FileNames;

		// Token: 0x040007F3 RID: 2035
		public int? ProfileVersion;
	}
}
