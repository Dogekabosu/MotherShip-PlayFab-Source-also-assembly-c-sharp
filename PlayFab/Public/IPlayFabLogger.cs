using System;
using System.Net;

namespace PlayFab.Public
{
	// Token: 0x02000179 RID: 377
	public interface IPlayFabLogger
	{
		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060005D5 RID: 1493
		// (set) Token: 0x060005D6 RID: 1494
		IPAddress ip { get; set; }

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060005D7 RID: 1495
		// (set) Token: 0x060005D8 RID: 1496
		int port { get; set; }

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060005D9 RID: 1497
		// (set) Token: 0x060005DA RID: 1498
		string url { get; set; }

		// Token: 0x060005DB RID: 1499
		void OnEnable();

		// Token: 0x060005DC RID: 1500
		void OnDisable();

		// Token: 0x060005DD RID: 1501
		void OnDestroy();
	}
}
