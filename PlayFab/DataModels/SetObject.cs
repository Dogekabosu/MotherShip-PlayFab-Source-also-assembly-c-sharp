using System;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x0200018D RID: 397
	[Serializable]
	public class SetObject : PlayFabBaseModel
	{
		// Token: 0x040007FF RID: 2047
		public object DataObject;

		// Token: 0x04000800 RID: 2048
		public bool? DeleteObject;

		// Token: 0x04000801 RID: 2049
		public string EscapedDataObject;

		// Token: 0x04000802 RID: 2050
		public string ObjectName;
	}
}
