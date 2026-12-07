using System;
using System.Runtime.InteropServices;

// Token: 0x0200003E RID: 62
public class CreateDeploymentRequest : MothershipRequest
{
	// Token: 0x06000351 RID: 849 RVA: 0x0000B933 File Offset: 0x00009B33
	internal CreateDeploymentRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateDeploymentRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000352 RID: 850 RVA: 0x0000B94F File Offset: 0x00009B4F
	internal static HandleRef getCPtr(CreateDeploymentRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000353 RID: 851 RVA: 0x0000B966 File Offset: 0x00009B66
	internal static HandleRef swigRelease(CreateDeploymentRequest obj)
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

	// Token: 0x06000354 RID: 852 RVA: 0x0000B9A0 File Offset: 0x00009BA0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateDeploymentRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000355 RID: 853 RVA: 0x0000BA20 File Offset: 0x00009C20
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.CreateDeploymentRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000071 RID: 113
	// (get) Token: 0x06000357 RID: 855 RVA: 0x0000BA5B File Offset: 0x00009C5B
	// (set) Token: 0x06000356 RID: 854 RVA: 0x0000BA40 File Offset: 0x00009C40
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateDeploymentRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateDeploymentRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000072 RID: 114
	// (get) Token: 0x06000359 RID: 857 RVA: 0x0000BA90 File Offset: 0x00009C90
	// (set) Token: 0x06000358 RID: 856 RVA: 0x0000BA75 File Offset: 0x00009C75
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateDeploymentRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateDeploymentRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000073 RID: 115
	// (get) Token: 0x0600035B RID: 859 RVA: 0x0000BAC5 File Offset: 0x00009CC5
	// (set) Token: 0x0600035A RID: 858 RVA: 0x0000BAAA File Offset: 0x00009CAA
	public string deploymentName
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateDeploymentRequest_deploymentName_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateDeploymentRequest_deploymentName_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000074 RID: 116
	// (get) Token: 0x0600035D RID: 861 RVA: 0x0000BAFA File Offset: 0x00009CFA
	// (set) Token: 0x0600035C RID: 860 RVA: 0x0000BADF File Offset: 0x00009CDF
	public string deploymentId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateDeploymentRequest_deploymentId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateDeploymentRequest_deploymentId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600035E RID: 862 RVA: 0x0000BB14 File Offset: 0x00009D14
	public CreateDeploymentRequest() : this(MothershipApiPINVOKE.new_CreateDeploymentRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000091 RID: 145
	private HandleRef swigCPtr;
}
