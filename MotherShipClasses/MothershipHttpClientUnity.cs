using System;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x020002E5 RID: 741
public class MothershipHttpClientUnity : MothershipSendHTTPRequestDelegateWrapper
{
	// Token: 0x06004496 RID: 17558 RVA: 0x000749BD File Offset: 0x00072BBD
	public MothershipHttpClientUnity(MothershipClientApiClient client, bool isRequestLoggingEnabled)
	{
		this.swigCMemOwn = false;
		this.client = client;
		this.isRequestLoggingEnabled = isRequestLoggingEnabled;
	}

	// Token: 0x06004497 RID: 17559 RVA: 0x000749DC File Offset: 0x00072BDC
	public override bool SendRequest(MothershipHTTPRequest request)
	{
		UnityWebRequest unityWebRequest = new UnityWebRequest(request.Path, request.Verb.ToString());
		byte[] data = null;
		if (request.Verb == MothershipHTTPVerbs.POST)
		{
			data = new UTF8Encoding().GetBytes(request.Body);
		}
		if (this.isRequestLoggingEnabled)
		{
			Debug.Log(string.Format("Mothership request body: {0}", request.Body));
		}
		unityWebRequest.uploadHandler = new UploadHandlerRaw(data);
		unityWebRequest.downloadHandler = new DownloadHandlerBuffer();
		foreach (MothershipHttpHeader mothershipHttpHeader in request.RequestHeaders)
		{
			if (this.isRequestLoggingEnabled)
			{
				Debug.Log(string.Format("Mothership request header: {0} {1})", mothershipHttpHeader.Name, mothershipHttpHeader.Value));
			}
			unityWebRequest.SetRequestHeader(mothershipHttpHeader.Name, mothershipHttpHeader.Value);
		}
		unityWebRequest.timeout = 15;
		MothershipHttpRunner.instance.SendRequest(unityWebRequest, request, delegate(MothershipHTTPResponse Response)
		{
			if (this.isRequestLoggingEnabled)
			{
				Debug.Log(string.Format("Mothership: Request to {0} status {1}", request.Path, Response.statusCode));
			}
			if (MothershipApiClient.getCPtr(this.client).Handle == IntPtr.Zero)
			{
				return;
			}
			this.client.ReceiveHttpResponse(Response);
		});
		return true;
	}

	// Token: 0x0400065E RID: 1630
	private MothershipClientApiClient client;

	// Token: 0x0400065F RID: 1631
	private bool isRequestLoggingEnabled;
}
