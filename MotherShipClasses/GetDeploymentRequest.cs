using System;
using System.Runtime.InteropServices;

// Token: 0x020000BB RID: 187
public class GetDeploymentRequest : MothershipRequest
{
	// Token: 0x060008D0 RID: 2256 RVA: 0x0001C34B File Offset: 0x0001A54B
	internal GetDeploymentRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetDeploymentRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060008D1 RID: 2257 RVA: 0x0001C367 File Offset: 0x0001A567
	internal static HandleRef getCPtr(GetDeploymentRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060008D2 RID: 2258 RVA: 0x0001C37E File Offset: 0x0001A57E
	internal static HandleRef swigRelease(GetDeploymentRequest obj)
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

	// Token: 0x060008D3 RID: 2259 RVA: 0x0001C3B8 File Offset: 0x0001A5B8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetDeploymentRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060008D4 RID: 2260 RVA: 0x0001C438 File Offset: 0x0001A638
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.GetDeploymentRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000151 RID: 337
	// (get) Token: 0x060008D6 RID: 2262 RVA: 0x0001C473 File Offset: 0x0001A673
	// (set) Token: 0x060008D5 RID: 2261 RVA: 0x0001C458 File Offset: 0x0001A658
	public string titleId
	{
		get
		{
			string deploymentRequest_titleId_get = MothershipApiPINVOKE.GetDeploymentRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return deploymentRequest_titleId_get;
		}
		set
		{
			MothershipApiPINVOKE.GetDeploymentRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000152 RID: 338
	// (get) Token: 0x060008D8 RID: 2264 RVA: 0x0001C4A8 File Offset: 0x0001A6A8
	// (set) Token: 0x060008D7 RID: 2263 RVA: 0x0001C48D File Offset: 0x0001A68D
	public string envId
	{
		get
		{
			string deploymentRequest_envId_get = MothershipApiPINVOKE.GetDeploymentRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return deploymentRequest_envId_get;
		}
		set
		{
			MothershipApiPINVOKE.GetDeploymentRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000153 RID: 339
	// (get) Token: 0x060008DA RID: 2266 RVA: 0x0001C4DD File Offset: 0x0001A6DD
	// (set) Token: 0x060008D9 RID: 2265 RVA: 0x0001C4C2 File Offset: 0x0001A6C2
	public string deploymentId
	{
		get
		{
			string deploymentRequest_deploymentId_get = MothershipApiPINVOKE.GetDeploymentRequest_deploymentId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return deploymentRequest_deploymentId_get;
		}
		set
		{
			MothershipApiPINVOKE.GetDeploymentRequest_deploymentId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060008DB RID: 2267 RVA: 0x0001C4F7 File Offset: 0x0001A6F7
	public GetDeploymentRequest() : this(MothershipApiPINVOKE.new_GetDeploymentRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040001C2 RID: 450
	private HandleRef swigCPtr;
}
