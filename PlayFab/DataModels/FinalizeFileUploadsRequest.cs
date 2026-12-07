using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x02000181 RID: 385
	[Serializable]
	public class FinalizeFileUploadsRequest : PlayFabRequestCommon
	{
		// Token: 0x040007DC RID: 2012
		public EntityKey Entity;

		// Token: 0x040007DD RID: 2013
		public List<string> FileNames;
	}
}
