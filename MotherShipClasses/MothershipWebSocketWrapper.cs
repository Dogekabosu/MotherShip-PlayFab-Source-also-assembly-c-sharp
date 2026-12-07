using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using NativeWebSocket;
using UnityEngine;

// Token: 0x020002F2 RID: 754
public class MothershipWebSocketWrapper : MothershipWebSocketDelegateWrapper
{
	// Token: 0x060044C2 RID: 17602 RVA: 0x0007526F File Offset: 0x0007346F
	public MothershipWebSocketWrapper(MothershipClientApiClient client)
	{
		this.swigCMemOwn = false;
		this._client = client;
		this._retryQueue = new MothershipWebSocketRetryQueue();
		this._websockets = new List<ActiveWebSocket>();
	}

	// Token: 0x060044C3 RID: 17603 RVA: 0x0007529C File Offset: 0x0007349C
	public void RefreshClientTokenHeaders()
	{
		foreach (ActiveWebSocket activeWebSocket in this._websockets)
		{
			activeWebSocket.websocket.SetRequestHeader(MothershipApi.MOTHERSHIP_CLIENT_TOKEN_HEADER, MothershipClientContext.Token);
			foreach (MothershipHttpHeader mothershipHttpHeader in activeWebSocket.requestData.RequestHeaders)
			{
				if (mothershipHttpHeader.Name == MothershipApi.MOTHERSHIP_CLIENT_TOKEN_HEADER)
				{
					mothershipHttpHeader.Value = MothershipClientContext.Token;
					break;
				}
			}
		}
	}

	// Token: 0x060044C4 RID: 17604 RVA: 0x00075354 File Offset: 0x00073554
	public void TickWebSockets(float deltaTime)
	{
		foreach (ActiveWebSocket activeWebSocket in this._websockets)
		{
			if (activeWebSocket.websocket.State == WebSocketState.Open)
			{
				activeWebSocket.websocket.DispatchMessageQueue();
			}
		}
		this._retryQueue.Tick(deltaTime);
	}

	// Token: 0x060044C5 RID: 17605 RVA: 0x000753C8 File Offset: 0x000735C8
	public override bool CreateConnection(MothershipOpenWebSocketEventArgs request)
	{
		MothershipWebSocketWrapper.<>c__DisplayClass6_0 CS$<>8__locals1 = new MothershipWebSocketWrapper.<>c__DisplayClass6_0();
		CS$<>8__locals1.request = request;
		CS$<>8__locals1.<>4__this = this;
		ActiveWebSocket activeWebSocket = this._websockets.Find((ActiveWebSocket ws) => ws.requestData.Path == CS$<>8__locals1.request.Path);
		if (activeWebSocket != null)
		{
			Action<MothershipOpenWebSocketEventArgs> resetSocket = activeWebSocket.resetSocket;
			if (resetSocket != null)
			{
				resetSocket(CS$<>8__locals1.request);
			}
			return true;
		}
		CS$<>8__locals1.aws = new ActiveWebSocket();
		CS$<>8__locals1.<CreateConnection>g__CreateSocket|1(CS$<>8__locals1.request);
		return true;
	}

	// Token: 0x060044C6 RID: 17606 RVA: 0x00075438 File Offset: 0x00073638
	public override bool CloseConnection(MothershipCloseWebSocketEventArgs request)
	{
		for (int i = 0; i < this._websockets.Count; i++)
		{
			ActiveWebSocket activeWebSocket = this._websockets[i];
			if (!(request.Path != activeWebSocket.requestData.Path))
			{
				try
				{
					activeWebSocket.websocket.Close();
				}
				catch
				{
					Debug.LogError("WebSocket " + request.Path + " failed to close");
				}
				this._retryQueue.RemoveSocket(activeWebSocket);
				this._websockets.RemoveAt(i);
				return true;
			}
		}
		return false;
	}

	// Token: 0x060044C7 RID: 17607 RVA: 0x000754D8 File Offset: 0x000736D8
	public void CloseConnections()
	{
		Task.Run(new Func<Task>(this.CloseConnectionsAsync)).GetAwaiter().GetResult();
	}

	// Token: 0x060044C8 RID: 17608 RVA: 0x00075504 File Offset: 0x00073704
	private Task CloseConnectionsAsync()
	{
		MothershipWebSocketWrapper.<CloseConnectionsAsync>d__9 <CloseConnectionsAsync>d__;
		<CloseConnectionsAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
		<CloseConnectionsAsync>d__.<>4__this = this;
		<CloseConnectionsAsync>d__.<>1__state = -1;
		<CloseConnectionsAsync>d__.<>t__builder.Start<MothershipWebSocketWrapper.<CloseConnectionsAsync>d__9>(ref <CloseConnectionsAsync>d__);
		return <CloseConnectionsAsync>d__.<>t__builder.Task;
	}

	// Token: 0x060044C9 RID: 17609 RVA: 0x00075547 File Offset: 0x00073747
	[CompilerGenerated]
	internal static void <CreateConnection>g__OnError|6_5(string error)
	{
		Debug.LogError("WebSocket erroring: " + error);
	}

	// Token: 0x04000675 RID: 1653
	private readonly MothershipClientApiClient _client;

	// Token: 0x04000676 RID: 1654
	private readonly MothershipWebSocketRetryQueue _retryQueue;

	// Token: 0x04000677 RID: 1655
	private readonly List<ActiveWebSocket> _websockets;
}
