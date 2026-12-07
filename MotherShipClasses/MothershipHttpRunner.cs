using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x020002E6 RID: 742
public class MothershipHttpRunner : MonoBehaviour
{
	// Token: 0x1700067D RID: 1661
	// (get) Token: 0x06004498 RID: 17560 RVA: 0x00074B2C File Offset: 0x00072D2C
	public static MothershipHttpRunner instance
	{
		get
		{
			MothershipHttpRunner.CreateInstance();
			return MothershipHttpRunner._instance;
		}
	}

	// Token: 0x06004499 RID: 17561 RVA: 0x00074B38 File Offset: 0x00072D38
	private static void CreateInstance()
	{
		if (MothershipHttpRunner._instance == null)
		{
			MothershipHttpRunner._instance = new GameObject(typeof(MothershipHttpRunner).Name).AddComponent<MothershipHttpRunner>();
		}
	}

	// Token: 0x0600449A RID: 17562 RVA: 0x00074B65 File Offset: 0x00072D65
	public virtual void Awake()
	{
		if (Application.isPlaying)
		{
			Object.DontDestroyOnLoad(this);
		}
		if (MothershipHttpRunner._instance != null)
		{
			MothershipHttpRunner._instance = null;
			Object.DestroyImmediate(base.gameObject);
		}
	}

	// Token: 0x0600449B RID: 17563 RVA: 0x00074B92 File Offset: 0x00072D92
	public void SendRequest(UnityWebRequest uwr, MothershipHTTPRequest request, Action<MothershipHTTPResponse> responseCallback)
	{
		base.StartCoroutine(this.SendRequestInternal(uwr, request, responseCallback));
	}

	// Token: 0x0600449C RID: 17564 RVA: 0x00074BA4 File Offset: 0x00072DA4
	public static void CancelAllRequests()
	{
		if (MothershipHttpRunner._instance == null)
		{
			return;
		}
		MothershipHttpRunner._instance.StopAllCoroutines();
		foreach (UnityWebRequest unityWebRequest in MothershipHttpRunner._instance.pendingRequests)
		{
			unityWebRequest.Abort();
			unityWebRequest.Dispose();
		}
		MothershipHttpRunner._instance.pendingRequests.Clear();
	}

	// Token: 0x0600449D RID: 17565 RVA: 0x00074C28 File Offset: 0x00072E28
	private IEnumerator SendRequestInternal(UnityWebRequest uwr, MothershipHTTPRequest request, Action<MothershipHTTPResponse> responseCallback)
	{
		SWIGTYPE_p_void cbData = request.cbData;
		this.pendingRequests.Add(uwr);
		yield return uwr.SendWebRequest();
		this.pendingRequests.Remove(uwr);
		MothershipHTTPResponse mothershipHTTPResponse = new MothershipHTTPResponse();
		mothershipHTTPResponse.statusCode = (int)uwr.responseCode;
		mothershipHTTPResponse.Body = uwr.downloadHandler.text;
		mothershipHTTPResponse.cbData = cbData;
		uwr.Dispose();
		responseCallback(mothershipHTTPResponse);
		yield break;
	}

	// Token: 0x04000660 RID: 1632
	private static MothershipHttpRunner _instance;

	// Token: 0x04000661 RID: 1633
	private readonly HashSet<UnityWebRequest> pendingRequests = new HashSet<UnityWebRequest>();
}
