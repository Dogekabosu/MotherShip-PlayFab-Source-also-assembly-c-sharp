using System;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x0200018B RID: 395
	[Serializable]
	public class ObjectResult : PlayFabBaseModel
	{
		// Token: 0x040007F7 RID: 2039
		public object DataObject;

		// Token: 0x040007F8 RID: 2040
		public string EscapedDataObject;

		// Token: 0x040007F9 RID: 2041
		public string ObjectName;
	}
}
