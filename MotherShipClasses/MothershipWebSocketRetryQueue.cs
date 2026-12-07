using System;
using System.Collections.Generic;

// Token: 0x020002F1 RID: 753
internal class MothershipWebSocketRetryQueue
{
	// Token: 0x060044BA RID: 17594 RVA: 0x000750F9 File Offset: 0x000732F9
	public void AddSocket(ActiveWebSocket socket)
	{
		if (this.GetRetryingSocket(socket) != null)
		{
			return;
		}
		this._websockets.Add(new MothershipWebSocketRetryQueue.RetryingWebSocket(socket));
	}

	// Token: 0x060044BB RID: 17595 RVA: 0x00075118 File Offset: 0x00073318
	public void RemoveSocket(ActiveWebSocket socket)
	{
		for (int i = 0; i < this._websockets.Count; i++)
		{
			if (this._websockets[i].Equals(socket))
			{
				this._websockets.RemoveAt(i);
				return;
			}
		}
	}

	// Token: 0x060044BC RID: 17596 RVA: 0x0007515C File Offset: 0x0007335C
	public void ClearSockets()
	{
		this._websockets.Clear();
	}

	// Token: 0x060044BD RID: 17597 RVA: 0x0007516C File Offset: 0x0007336C
	public void RetrySocket(ActiveWebSocket socket)
	{
		MothershipWebSocketRetryQueue.RetryingWebSocket retryingSocket = this.GetRetryingSocket(socket);
		if (retryingSocket != null)
		{
			retryingSocket.Retry();
		}
	}

	// Token: 0x060044BE RID: 17598 RVA: 0x0007518C File Offset: 0x0007338C
	public void ResetSocket(ActiveWebSocket socket)
	{
		MothershipWebSocketRetryQueue.RetryingWebSocket retryingSocket = this.GetRetryingSocket(socket);
		if (retryingSocket != null)
		{
			retryingSocket.Reset();
		}
	}

	// Token: 0x060044BF RID: 17599 RVA: 0x000751AC File Offset: 0x000733AC
	public void Tick(float deltaSeconds)
	{
		foreach (MothershipWebSocketRetryQueue.RetryingWebSocket retryingWebSocket in this._websockets)
		{
			retryingWebSocket.Tick(deltaSeconds);
		}
	}

	// Token: 0x060044C0 RID: 17600 RVA: 0x00075200 File Offset: 0x00073400
	private MothershipWebSocketRetryQueue.RetryingWebSocket GetRetryingSocket(ActiveWebSocket socket)
	{
		foreach (MothershipWebSocketRetryQueue.RetryingWebSocket retryingWebSocket in this._websockets)
		{
			if (retryingWebSocket.Equals(socket))
			{
				return retryingWebSocket;
			}
		}
		return null;
	}

	// Token: 0x04000672 RID: 1650
	private const float MAX_RETRY_SECONDS = 120f;

	// Token: 0x04000673 RID: 1651
	private const float INITIAL_RETRY_SECONDS = 5f;

	// Token: 0x04000674 RID: 1652
	private readonly List<MothershipWebSocketRetryQueue.RetryingWebSocket> _websockets = new List<MothershipWebSocketRetryQueue.RetryingWebSocket>();

	// Token: 0x020003FC RID: 1020
	private class RetryingWebSocket : IEquatable<ActiveWebSocket>
	{
		// Token: 0x0600497A RID: 18810 RVA: 0x0007A9AE File Offset: 0x00078BAE
		public RetryingWebSocket(ActiveWebSocket socket)
		{
			this._websocket = socket;
		}

		// Token: 0x0600497B RID: 18811 RVA: 0x0007A9D3 File Offset: 0x00078BD3
		public void Retry()
		{
			this._retryEnabled = true;
		}

		// Token: 0x0600497C RID: 18812 RVA: 0x0007A9DC File Offset: 0x00078BDC
		public void Reset()
		{
			this._timeLeft = 5f;
			this._lastSetTime = this._timeLeft;
		}

		// Token: 0x0600497D RID: 18813 RVA: 0x0007A9F8 File Offset: 0x00078BF8
		public void Tick(float deltaSeconds)
		{
			if (!this._retryEnabled)
			{
				return;
			}
			this._timeLeft -= deltaSeconds;
			if (this._timeLeft > 0f)
			{
				return;
			}
			this._timeLeft = MathF.Min(this._lastSetTime * 2f, 120f);
			this._lastSetTime = this._timeLeft;
			this._retryEnabled = false;
			Action<MothershipOpenWebSocketEventArgs> resetSocket = this._websocket.resetSocket;
			if (resetSocket == null)
			{
				return;
			}
			resetSocket(this._websocket.requestData);
		}

		// Token: 0x0600497E RID: 18814 RVA: 0x0007AA79 File Offset: 0x00078C79
		public bool Equals(ActiveWebSocket other)
		{
			return this._websocket == other;
		}

		// Token: 0x0400079D RID: 1949
		private readonly ActiveWebSocket _websocket;

		// Token: 0x0400079E RID: 1950
		private float _lastSetTime = 5f;

		// Token: 0x0400079F RID: 1951
		private float _timeLeft = 5f;

		// Token: 0x040007A0 RID: 1952
		private bool _retryEnabled;
	}
}
