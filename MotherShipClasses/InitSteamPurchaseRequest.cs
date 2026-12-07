using System;
using System.Runtime.InteropServices;

// Token: 0x0200010F RID: 271
public class InitSteamPurchaseRequest : MothershipRequest
{
	// Token: 0x06000C67 RID: 3175 RVA: 0x00027B2F File Offset: 0x00025D2F
	internal InitSteamPurchaseRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.InitSteamPurchaseRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000C68 RID: 3176 RVA: 0x00027B4B File Offset: 0x00025D4B
	internal static HandleRef getCPtr(InitSteamPurchaseRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000C69 RID: 3177 RVA: 0x00027B62 File Offset: 0x00025D62
	internal static HandleRef swigRelease(InitSteamPurchaseRequest obj)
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

	// Token: 0x06000C6A RID: 3178 RVA: 0x00027B9C File Offset: 0x00025D9C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_InitSteamPurchaseRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000C6B RID: 3179 RVA: 0x00027C1C File Offset: 0x00025E1C
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.InitSteamPurchaseRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170001B4 RID: 436
	// (get) Token: 0x06000C6D RID: 3181 RVA: 0x00027C57 File Offset: 0x00025E57
	// (set) Token: 0x06000C6C RID: 3180 RVA: 0x00027C3C File Offset: 0x00025E3C
	public string OfferId
	{
		get
		{
			string result = MothershipApiPINVOKE.InitSteamPurchaseRequest_OfferId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.InitSteamPurchaseRequest_OfferId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001B5 RID: 437
	// (get) Token: 0x06000C6F RID: 3183 RVA: 0x00027C8C File Offset: 0x00025E8C
	// (set) Token: 0x06000C6E RID: 3182 RVA: 0x00027C71 File Offset: 0x00025E71
	public string OfferDisplayId
	{
		get
		{
			string result = MothershipApiPINVOKE.InitSteamPurchaseRequest_OfferDisplayId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.InitSteamPurchaseRequest_OfferDisplayId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001B6 RID: 438
	// (get) Token: 0x06000C71 RID: 3185 RVA: 0x00027CC1 File Offset: 0x00025EC1
	// (set) Token: 0x06000C70 RID: 3184 RVA: 0x00027CA6 File Offset: 0x00025EA6
	public int OfferDisplayIndex
	{
		get
		{
			int result = MothershipApiPINVOKE.InitSteamPurchaseRequest_OfferDisplayIndex_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.InitSteamPurchaseRequest_OfferDisplayIndex_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000C72 RID: 3186 RVA: 0x00027CDB File Offset: 0x00025EDB
	public InitSteamPurchaseRequest() : this(MothershipApiPINVOKE.new_InitSteamPurchaseRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000280 RID: 640
	private HandleRef swigCPtr;
}
