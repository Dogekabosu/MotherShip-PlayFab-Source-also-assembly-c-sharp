using System;
using System.Runtime.InteropServices;

// Token: 0x020000C3 RID: 195
public class GetEnvironmentRequest : MothershipRequest
{
	// Token: 0x0600091A RID: 2330 RVA: 0x0001D1EB File Offset: 0x0001B3EB
	internal GetEnvironmentRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetEnvironmentRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600091B RID: 2331 RVA: 0x0001D207 File Offset: 0x0001B407
	internal static HandleRef getCPtr(GetEnvironmentRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600091C RID: 2332 RVA: 0x0001D21E File Offset: 0x0001B41E
	internal static HandleRef swigRelease(GetEnvironmentRequest obj)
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

	// Token: 0x0600091D RID: 2333 RVA: 0x0001D258 File Offset: 0x0001B458
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetEnvironmentRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600091E RID: 2334 RVA: 0x0001D2D8 File Offset: 0x0001B4D8
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.GetEnvironmentRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000159 RID: 345
	// (get) Token: 0x06000920 RID: 2336 RVA: 0x0001D313 File Offset: 0x0001B513
	// (set) Token: 0x0600091F RID: 2335 RVA: 0x0001D2F8 File Offset: 0x0001B4F8
	public string titleId
	{
		get
		{
			string environmentRequest_titleId_get = MothershipApiPINVOKE.GetEnvironmentRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return environmentRequest_titleId_get;
		}
		set
		{
			MothershipApiPINVOKE.GetEnvironmentRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700015A RID: 346
	// (get) Token: 0x06000922 RID: 2338 RVA: 0x0001D348 File Offset: 0x0001B548
	// (set) Token: 0x06000921 RID: 2337 RVA: 0x0001D32D File Offset: 0x0001B52D
	public string envId
	{
		get
		{
			string environmentRequest_envId_get = MothershipApiPINVOKE.GetEnvironmentRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return environmentRequest_envId_get;
		}
		set
		{
			MothershipApiPINVOKE.GetEnvironmentRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000923 RID: 2339 RVA: 0x0001D362 File Offset: 0x0001B562
	public GetEnvironmentRequest() : this(MothershipApiPINVOKE.new_GetEnvironmentRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040001D0 RID: 464
	private HandleRef swigCPtr;
}
