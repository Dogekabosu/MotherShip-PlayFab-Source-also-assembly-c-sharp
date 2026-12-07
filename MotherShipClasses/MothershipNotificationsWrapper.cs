using System;
using System.Runtime.CompilerServices;
using NativeWebSocket;
using UnityEngine;

// Token: 0x020002E9 RID: 745
public class MothershipNotificationsWrapper : NotificationsMessageDelegateWrapper
{
	// Token: 0x1700067E RID: 1662
	// (get) Token: 0x060044A3 RID: 17571 RVA: 0x00074CF9 File Offset: 0x00072EF9
	public WebSocketState SocketState
	{
		get
		{
			return this._state;
		}
	}

	// Token: 0x060044A4 RID: 17572 RVA: 0x00074D01 File Offset: 0x00072F01
	public MothershipNotificationsWrapper([NativeInteger] Action<IntPtr> onOpen = null, [NativeInteger] Action<NotificationsMessageResponse, IntPtr> onMessage = null, [NativeInteger] Action<IntPtr> onClose = null, [NativeInteger] Action<IntPtr> onError = null)
	{
		this.swigCMemOwn = false;
		this._onOpen = onOpen;
		this._onMessage = onMessage;
		this._onClose = onClose;
		this._onError = onError;
		this._state = WebSocketState.Closed;
	}

	// Token: 0x060044A5 RID: 17573 RVA: 0x00074D34 File Offset: 0x00072F34
	public override void OnOpenCallback([NativeInteger] IntPtr userData)
	{
		this._state = WebSocketState.Open;
		Action<IntPtr> onOpen = this._onOpen;
		if (onOpen == null)
		{
			return;
		}
		onOpen(userData);
	}

	// Token: 0x060044A6 RID: 17574 RVA: 0x00074D50 File Offset: 0x00072F50
	public override void OnMessageCallback(MothershipWebSocketMessage message, [NativeInteger] IntPtr userData)
	{
		NotificationsMessageResponse notificationsMessageResponse = NotificationsMessageResponse.FromWebSocketMessage(message);
		if (notificationsMessageResponse == null)
		{
			Debug.LogError("Notification message is invalid");
			return;
		}
		Action<NotificationsMessageResponse, IntPtr> onMessage = this._onMessage;
		if (onMessage == null)
		{
			return;
		}
		onMessage(notificationsMessageResponse, userData);
	}

	// Token: 0x060044A7 RID: 17575 RVA: 0x00074D84 File Offset: 0x00072F84
	public override void OnCloseCallback([NativeInteger] IntPtr userData)
	{
		this._state = WebSocketState.Closed;
		Action<IntPtr> onClose = this._onClose;
		if (onClose == null)
		{
			return;
		}
		onClose(userData);
	}

	// Token: 0x060044A8 RID: 17576 RVA: 0x00074D9E File Offset: 0x00072F9E
	public override void OnErrorCallback([NativeInteger] IntPtr userData)
	{
		Action<IntPtr> onError = this._onError;
		if (onError == null)
		{
			return;
		}
		onError(userData);
	}

	// Token: 0x04000663 RID: 1635
	private WebSocketState _state;

	// Token: 0x04000664 RID: 1636
	[NativeInteger]
	private readonly Action<IntPtr> _onOpen;

	// Token: 0x04000665 RID: 1637
	[NativeInteger]
	private readonly Action<NotificationsMessageResponse, IntPtr> _onMessage;

	// Token: 0x04000666 RID: 1638
	[NativeInteger]
	private readonly Action<IntPtr> _onClose;

	// Token: 0x04000667 RID: 1639
	[NativeInteger]
	private readonly Action<IntPtr> _onError;
}
