using System;
using System.Runtime.InteropServices;

// Token: 0x020001B1 RID: 433
public class MothershipRefreshIAPRequest : MothershipRequest
{
	// Token: 0x060031DD RID: 12765 RVA: 0x00042A1C File Offset: 0x00040C1C
	internal MothershipRefreshIAPRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.MothershipRefreshIAPRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060031DE RID: 12766 RVA: 0x00042A38 File Offset: 0x00040C38
	internal static HandleRef getCPtr(MothershipRefreshIAPRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060031DF RID: 12767 RVA: 0x00042A4F File Offset: 0x00040C4F
	internal static HandleRef swigRelease(MothershipRefreshIAPRequest obj)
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

	// Token: 0x060031E0 RID: 12768 RVA: 0x00042A88 File Offset: 0x00040C88
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipRefreshIAPRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060031E1 RID: 12769 RVA: 0x00042B08 File Offset: 0x00040D08
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.MothershipRefreshIAPRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060031E2 RID: 12770 RVA: 0x00042B28 File Offset: 0x00040D28
	public MothershipRefreshIAPRequest() : this(MothershipApiPINVOKE.new_MothershipRefreshIAPRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040003E7 RID: 999
	private HandleRef swigCPtr;
}
