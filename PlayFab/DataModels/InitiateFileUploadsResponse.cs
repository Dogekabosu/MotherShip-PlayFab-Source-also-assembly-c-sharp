using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x0200018A RID: 394
	[Serializable]
	public class InitiateFileUploadsResponse : PlayFabResultCommon
	{
		// Token: 0x040007F4 RID: 2036
		public EntityKey Entity;

		// Token: 0x040007F5 RID: 2037
		public int ProfileVersion;

		// Token: 0x040007F6 RID: 2038
		public List<InitiateFileUploadMetadata> UploadDetails;
	}
}
