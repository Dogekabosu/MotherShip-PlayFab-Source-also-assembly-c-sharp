using System;
using System.Runtime.InteropServices;

// Token: 0x020000CE RID: 206
public class GetMySubscriptionsRequest : MothershipRequest
{
	// Token: 0x0600097B RID: 2427 RVA: 0x0001E8B8 File Offset: 0x0001CAB8
	internal GetMySubscriptionsRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetMySubscriptionsRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600097C RID: 2428 RVA: 0x0001E8D4 File Offset: 0x0001CAD4
	internal static HandleRef getCPtr(GetMySubscriptionsRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600097D RID: 2429 RVA: 0x0001E8EB File Offset: 0x0001CAEB
	internal static HandleRef swigRelease(GetMySubscriptionsRequest obj)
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

	// Token: 0x0600097E RID: 2430 RVA: 0x0001E924 File Offset: 0x0001CB24
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetMySubscriptionsRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600097F RID: 2431 RVA: 0x0001E9A4 File Offset: 0x0001CBA4
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.GetMySubscriptionsRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000980 RID: 2432 RVA: 0x0001E9C4 File Offset: 0x0001CBC4
	public GetMySubscriptionsRequest() : this(MothershipApiPINVOKE.new_GetMySubscriptionsRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040001ED RID: 493
	private HandleRef swigCPtr;
}
