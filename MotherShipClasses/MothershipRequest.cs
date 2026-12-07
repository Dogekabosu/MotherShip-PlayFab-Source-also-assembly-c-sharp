using System;
using System.Runtime.InteropServices;

// Token: 0x020001B5 RID: 437
public class MothershipRequest : IDisposable
{
	// Token: 0x0600323C RID: 12860 RVA: 0x000437DB File Offset: 0x000419DB
	internal MothershipRequest(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600323D RID: 12861 RVA: 0x000437F7 File Offset: 0x000419F7
	internal static HandleRef getCPtr(MothershipRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600323E RID: 12862 RVA: 0x0004380E File Offset: 0x00041A0E
	internal static HandleRef swigRelease(MothershipRequest obj)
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

	// Token: 0x0600323F RID: 12863 RVA: 0x00043848 File Offset: 0x00041A48
	~MothershipRequest()
	{
		this.Dispose(false);
	}

	// Token: 0x06003240 RID: 12864 RVA: 0x00043878 File Offset: 0x00041A78
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003241 RID: 12865 RVA: 0x00043888 File Offset: 0x00041A88
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06003242 RID: 12866 RVA: 0x00043900 File Offset: 0x00041B00
	public virtual SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.MothershipRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003243 RID: 12867 RVA: 0x00043920 File Offset: 0x00041B20
	public void ProcessResponse(MothershipHTTPResponse response, MothershipResponse responseInstance, MothershipRequestCompleteDelegateWrapper delegate_)
	{
		MothershipApiPINVOKE.MothershipRequest_ProcessResponse(this.swigCPtr, MothershipHTTPResponse.getCPtr(response), MothershipResponse.getCPtr(responseInstance), MothershipRequestCompleteDelegateWrapper.getCPtr(delegate_));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x17000387 RID: 903
	// (get) Token: 0x06003245 RID: 12869 RVA: 0x00043967 File Offset: 0x00041B67
	// (set) Token: 0x06003244 RID: 12868 RVA: 0x0004394C File Offset: 0x00041B4C
	public IntPtr userData
	{
		get
		{
			IntPtr result = MothershipApiPINVOKE.MothershipRequest_userData_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipRequest_userData_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000388 RID: 904
	// (get) Token: 0x06003247 RID: 12871 RVA: 0x000439A4 File Offset: 0x00041BA4
	// (set) Token: 0x06003246 RID: 12870 RVA: 0x00043981 File Offset: 0x00041B81
	public SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipPrincipal_t principal
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipRequest_principal_get(this.swigCPtr);
			SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipPrincipal_t result = (intPtr == IntPtr.Zero) ? null : new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipPrincipal_t(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipRequest_principal_set(this.swigCPtr, SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipPrincipal_t.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000389 RID: 905
	// (get) Token: 0x06003249 RID: 12873 RVA: 0x000439FC File Offset: 0x00041BFC
	// (set) Token: 0x06003248 RID: 12872 RVA: 0x000439E1 File Offset: 0x00041BE1
	public bool isShared
	{
		get
		{
			bool result = MothershipApiPINVOKE.MothershipRequest_isShared_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipRequest_isShared_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x040003EC RID: 1004
	private HandleRef swigCPtr;

	// Token: 0x040003ED RID: 1005
	protected bool swigCMemOwn;
}
