using System;
using System.Runtime.InteropServices;

// Token: 0x0200017A RID: 378
public class LogInWithSynthesisVRRequest : LoginRequest
{
	// Token: 0x060011DC RID: 4572 RVA: 0x00037875 File Offset: 0x00035A75
	internal LogInWithSynthesisVRRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.LogInWithSynthesisVRRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060011DD RID: 4573 RVA: 0x00037891 File Offset: 0x00035A91
	internal static HandleRef getCPtr(LogInWithSynthesisVRRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060011DE RID: 4574 RVA: 0x000378A8 File Offset: 0x00035AA8
	internal static HandleRef swigRelease(LogInWithSynthesisVRRequest obj)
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

	// Token: 0x060011DF RID: 4575 RVA: 0x000378E0 File Offset: 0x00035AE0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_LogInWithSynthesisVRRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x17000281 RID: 641
	// (get) Token: 0x060011E1 RID: 4577 RVA: 0x0003797B File Offset: 0x00035B7B
	// (set) Token: 0x060011E0 RID: 4576 RVA: 0x00037960 File Offset: 0x00035B60
	public long DeviceId
	{
		get
		{
			long result = MothershipApiPINVOKE.LogInWithSynthesisVRRequest_DeviceId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LogInWithSynthesisVRRequest_DeviceId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060011E2 RID: 4578 RVA: 0x00037995 File Offset: 0x00035B95
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.LogInWithSynthesisVRRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060011E3 RID: 4579 RVA: 0x000379B5 File Offset: 0x00035BB5
	public LogInWithSynthesisVRRequest() : this(MothershipApiPINVOKE.new_LogInWithSynthesisVRRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400035F RID: 863
	private HandleRef swigCPtr;
}
