using System;
using System.Runtime.InteropServices;

// Token: 0x02000171 RID: 369
public class LoginRequest : MothershipRequest
{
	// Token: 0x06001176 RID: 4470 RVA: 0x000368DC File Offset: 0x00034ADC
	internal LoginRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.LoginRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06001177 RID: 4471 RVA: 0x000368F8 File Offset: 0x00034AF8
	internal static HandleRef getCPtr(LoginRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06001178 RID: 4472 RVA: 0x0003690F File Offset: 0x00034B0F
	internal static HandleRef swigRelease(LoginRequest obj)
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

	// Token: 0x06001179 RID: 4473 RVA: 0x00036948 File Offset: 0x00034B48
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_LoginRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600117A RID: 4474 RVA: 0x000369C8 File Offset: 0x00034BC8
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.LoginRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x04000356 RID: 854
	private HandleRef swigCPtr;
}
