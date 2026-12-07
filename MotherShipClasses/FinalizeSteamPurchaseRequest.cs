using System;
using System.Runtime.InteropServices;

// Token: 0x020000AF RID: 175
public class FinalizeSteamPurchaseRequest : MothershipRequest
{
	// Token: 0x0600081D RID: 2077 RVA: 0x0001A57B File Offset: 0x0001877B
	internal FinalizeSteamPurchaseRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.FinalizeSteamPurchaseRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600081E RID: 2078 RVA: 0x0001A597 File Offset: 0x00018797
	internal static HandleRef getCPtr(FinalizeSteamPurchaseRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600081F RID: 2079 RVA: 0x0001A5AE File Offset: 0x000187AE
	internal static HandleRef swigRelease(FinalizeSteamPurchaseRequest obj)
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

	// Token: 0x06000820 RID: 2080 RVA: 0x0001A5E8 File Offset: 0x000187E8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_FinalizeSteamPurchaseRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000821 RID: 2081 RVA: 0x0001A668 File Offset: 0x00018868
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.FinalizeSteamPurchaseRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000132 RID: 306
	// (get) Token: 0x06000823 RID: 2083 RVA: 0x0001A6A3 File Offset: 0x000188A3
	// (set) Token: 0x06000822 RID: 2082 RVA: 0x0001A688 File Offset: 0x00018888
	public string SteamOrderId
	{
		get
		{
			string result = MothershipApiPINVOKE.FinalizeSteamPurchaseRequest_SteamOrderId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.FinalizeSteamPurchaseRequest_SteamOrderId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000824 RID: 2084 RVA: 0x0001A6BD File Offset: 0x000188BD
	public FinalizeSteamPurchaseRequest() : this(MothershipApiPINVOKE.new_FinalizeSteamPurchaseRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400019D RID: 413
	private HandleRef swigCPtr;
}
