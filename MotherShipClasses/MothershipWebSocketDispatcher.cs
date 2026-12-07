using System;
using UnityEngine;

// Token: 0x020002F0 RID: 752
public class MothershipWebSocketDispatcher : MonoBehaviour
{
	// Token: 0x1700067F RID: 1663
	// (get) Token: 0x060044B4 RID: 17588 RVA: 0x00075029 File Offset: 0x00073229
	public static MothershipWebSocketDispatcher instance
	{
		get
		{
			if (MothershipWebSocketDispatcher._instance == null)
			{
				MothershipWebSocketDispatcher._instance = Object.FindFirstObjectByType<MothershipWebSocketDispatcher>();
				if (MothershipWebSocketDispatcher._instance == null)
				{
					MothershipWebSocketDispatcher._instance = new GameObject("MothershipWebSocketDispatcher").AddComponent<MothershipWebSocketDispatcher>();
				}
			}
			return MothershipWebSocketDispatcher._instance;
		}
	}

	// Token: 0x060044B5 RID: 17589 RVA: 0x00075068 File Offset: 0x00073268
	public void Awake()
	{
		if (MothershipWebSocketDispatcher._instance != null && MothershipWebSocketDispatcher._instance != this)
		{
			Debug.LogWarning("WebSocket: Duplicate MothershipWebSocketDispatcher found. Destroying.");
			Object.DestroyImmediate(base.gameObject);
			return;
		}
		MothershipWebSocketDispatcher._instance = this;
		Object.DontDestroyOnLoad(base.gameObject);
	}

	// Token: 0x060044B6 RID: 17590 RVA: 0x000750B6 File Offset: 0x000732B6
	public void Update()
	{
		if (MothershipWebSocketDispatcher._isApplicationQuitting)
		{
			return;
		}
		MothershipClientApiUnity.TickWebSockets(Time.deltaTime);
	}

	// Token: 0x060044B7 RID: 17591 RVA: 0x000750CA File Offset: 0x000732CA
	private void OnApplicationQuit()
	{
		MothershipWebSocketDispatcher._isApplicationQuitting = true;
		MothershipClientApiUnity.CloseWebSockets();
	}

	// Token: 0x060044B8 RID: 17592 RVA: 0x000750D7 File Offset: 0x000732D7
	private void OnDestroy()
	{
		if (MothershipWebSocketDispatcher._instance == this)
		{
			MothershipClientApiUnity.CloseWebSockets();
			MothershipWebSocketDispatcher._instance = null;
		}
	}

	// Token: 0x04000670 RID: 1648
	private static MothershipWebSocketDispatcher _instance;

	// Token: 0x04000671 RID: 1649
	private static bool _isApplicationQuitting;
}
