using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x0200017E RID: 382
	[Serializable]
	public class DeleteFilesRequest : PlayFabRequestCommon
	{
		// Token: 0x040007D5 RID: 2005
		public EntityKey Entity;

		// Token: 0x040007D6 RID: 2006
		public List<string> FileNames;

		// Token: 0x040007D7 RID: 2007
		public int? ProfileVersion;
	}
}
