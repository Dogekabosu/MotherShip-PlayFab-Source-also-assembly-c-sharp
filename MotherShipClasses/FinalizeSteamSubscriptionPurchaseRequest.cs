using System;
using System.Runtime.InteropServices;

// Token: 0x020000B2 RID: 178
public class FinalizeSteamSubscriptionPurchaseRequest : MothershipRequest
{
	// Token: 0x06000835 RID: 2101 RVA: 0x0001A9DF File Offset: 0x00018BDF
	internal FinalizeSteamSubscriptionPurchaseRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.FinalizeSteamSubscriptionPurchaseRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000836 RID: 2102 RVA: 0x0001A9FB File Offset: 0x00018BFB
	internal static HandleRef getCPtr(FinalizeSteamSubscriptionPurchaseRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000837 RID: 2103 RVA: 0x0001AA12 File Offset: 0x00018C12
	internal static HandleRef swigRelease(FinalizeSteamSubscriptionPurchaseRequest obj)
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

	// Token: 0x06000838 RID: 2104 RVA: 0x0001AA4C File Offset: 0x00018C4C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_FinalizeSteamSubscriptionPurchaseRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x17000134 RID: 308
	// (get) Token: 0x0600083A RID: 2106 RVA: 0x0001AAE7 File Offset: 0x00018CE7
	// (set) Token: 0x06000839 RID: 2105 RVA: 0x0001AACC File Offset: 0x00018CCC
	public string SteamOrderId
	{
		get
		{
			string result = MothershipApiPINVOKE.FinalizeSteamSubscriptionPurchaseRequest_SteamOrderId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.FinalizeSteamSubscriptionPurchaseRequest_SteamOrderId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600083B RID: 2107 RVA: 0x0001AB01 File Offset: 0x00018D01
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.FinalizeSteamSubscriptionPurchaseRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600083C RID: 2108 RVA: 0x0001AB21 File Offset: 0x00018D21
	public FinalizeSteamSubscriptionPurchaseRequest() : this(MothershipApiPINVOKE.new_FinalizeSteamSubscriptionPurchaseRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040001A0 RID: 416
	private HandleRef swigCPtr;
}
