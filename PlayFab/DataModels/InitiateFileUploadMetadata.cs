using System;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x02000188 RID: 392
	[Serializable]
	public class InitiateFileUploadMetadata : PlayFabBaseModel
	{
		// Token: 0x040007EF RID: 2031
		public string FileName;

		// Token: 0x040007F0 RID: 2032
		public string UploadUrl;
	}
}
