using System;
using PlayFab.SharedModels;

namespace PlayFab.EventsModels
{
	// Token: 0x02000174 RID: 372
	[Serializable]
	public class EventContents : PlayFabBaseModel
	{
		// Token: 0x040007B0 RID: 1968
		public EntityKey Entity;

		// Token: 0x040007B1 RID: 1969
		public string EventNamespace;

		// Token: 0x040007B2 RID: 1970
		public string Name;

		// Token: 0x040007B3 RID: 1971
		public string OriginalId;

		// Token: 0x040007B4 RID: 1972
		public DateTime? OriginalTimestamp;

		// Token: 0x040007B5 RID: 1973
		public object Payload;

		// Token: 0x040007B6 RID: 1974
		public string PayloadJSON;
	}
}
