using System;
using System.Runtime.InteropServices;

// Token: 0x02000110 RID: 272
public class InitSteamPurchaseResponse : MothershipResponse
{
	// Token: 0x06000C73 RID: 3187 RVA: 0x00027CF6 File Offset: 0x00025EF6
	internal InitSteamPurchaseResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.InitSteamPurchaseResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000C74 RID: 3188 RVA: 0x00027D12 File Offset: 0x00025F12
	internal static HandleRef getCPtr(InitSteamPurchaseResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000C75 RID: 3189 RVA: 0x00027D29 File Offset: 0x00025F29
	internal static HandleRef swigRelease(InitSteamPurchaseResponse obj)
	{
		if (obj == null)
		{
			return new HandleRef(null, IntPtr.Zero);
		}
		if (!obj.swigCMemOwn)
		{
			throw new ApplicationException("Cannot release ownership as memory is not owned");
		}
		HandleRef result = obj.swigCPtr;
		obj.swigCMemOwn = false;
		obj.Dispose();
		return result;
	}

	// Token: 0x06000C76 RID: 3190 RVA: 0x00027D60 File Offset: 0x00025F60
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_InitSteamPurchaseResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000C77 RID: 3191 RVA: 0x00027DE0 File Offset: 0x00025FE0
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.InitSteamPurchaseResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000C78 RID: 3192 RVA: 0x00027DFC File Offset: 0x00025FFC
	public static InitSteamPurchaseResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.InitSteamPurchaseResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		InitSteamPurchaseResponse result = (intPtr == IntPtr.Zero) ? null : new InitSteamPurchaseResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170001B7 RID: 439
	// (get) Token: 0x06000C7A RID: 3194 RVA: 0x00027E54 File Offset: 0x00026054
	// (set) Token: 0x06000C79 RID: 3193 RVA: 0x00027E39 File Offset: 0x00026039
	public string SteamOrderId
	{
		get
		{
			string result = MothershipApiPINVOKE.InitSteamPurchaseResponse_SteamOrderId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.InitSteamPurchaseResponse_SteamOrderId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001B8 RID: 440
	// (get) Token: 0x06000C7C RID: 3196 RVA: 0x00027E89 File Offset: 0x00026089
	// (set) Token: 0x06000C7B RID: 3195 RVA: 0x00027E6E File Offset: 0x0002606E
	public string SteamTransactionId
	{
		get
		{
			string result = MothershipApiPINVOKE.InitSteamPurchaseResponse_SteamTransactionId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.InitSteamPurchaseResponse_SteamTransactionId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000C7D RID: 3197 RVA: 0x00027EA3 File Offset: 0x000260A3
	public InitSteamPurchaseResponse() : this(MothershipApiPINVOKE.new_InitSteamPurchaseResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000281 RID: 641
	private HandleRef swigCPtr;
}
