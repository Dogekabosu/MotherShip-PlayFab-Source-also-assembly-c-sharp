using System;
using NativeWebSocket;

// Token: 0x020002F3 RID: 755
internal class ActiveWebSocket
{
	// Token: 0x04000678 RID: 1656
	public WebSocket websocket;

	// Token: 0x04000679 RID: 1657
	public MothershipOpenWebSocketEventArgs requestData;

	// Token: 0x0400067A RID: 1658
	public Action<MothershipOpenWebSocketEventArgs> resetSocket;
}
