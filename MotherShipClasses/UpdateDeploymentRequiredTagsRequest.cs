using System;
using System.Runtime.InteropServices;

// Token: 0x0200027B RID: 635
public class UpdateDeploymentRequiredTagsRequest : MothershipRequest
{
	// Token: 0x06003F7F RID: 16255 RVA: 0x0006585B File Offset: 0x00063A5B
	internal UpdateDeploymentRequiredTagsRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateDeploymentRequiredTagsRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003F80 RID: 16256 RVA: 0x00065877 File Offset: 0x00063A77
	internal static HandleRef getCPtr(UpdateDeploymentRequiredTagsRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003F81 RID: 16257 RVA: 0x0006588E File Offset: 0x00063A8E
	internal static HandleRef swigRelease(UpdateDeploymentRequiredTagsRequest obj)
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

	// Token: 0x06003F82 RID: 16258 RVA: 0x000658C8 File Offset: 0x00063AC8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateDeploymentRequiredTagsRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003F83 RID: 16259 RVA: 0x00065948 File Offset: 0x00063B48
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.UpdateDeploymentRequiredTagsRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170005B9 RID: 1465
	// (get) Token: 0x06003F85 RID: 16261 RVA: 0x00065983 File Offset: 0x00063B83
	// (set) Token: 0x06003F84 RID: 16260 RVA: 0x00065968 File Offset: 0x00063B68
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateDeploymentRequiredTagsRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateDeploymentRequiredTagsRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005BA RID: 1466
	// (get) Token: 0x06003F87 RID: 16263 RVA: 0x000659B8 File Offset: 0x00063BB8
	// (set) Token: 0x06003F86 RID: 16262 RVA: 0x0006599D File Offset: 0x00063B9D
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateDeploymentRequiredTagsRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateDeploymentRequiredTagsRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005BB RID: 1467
	// (get) Token: 0x06003F89 RID: 16265 RVA: 0x000659ED File Offset: 0x00063BED
	// (set) Token: 0x06003F88 RID: 16264 RVA: 0x000659D2 File Offset: 0x00063BD2
	public string deploymentId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateDeploymentRequiredTagsRequest_deploymentId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateDeploymentRequiredTagsRequest_deploymentId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005BC RID: 1468
	// (get) Token: 0x06003F8B RID: 16267 RVA: 0x00065A28 File Offset: 0x00063C28
	// (set) Token: 0x06003F8A RID: 16266 RVA: 0x00065A07 File Offset: 0x00063C07
	public StringVector tags
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.UpdateDeploymentRequiredTagsRequest_tags_get(this.swigCPtr);
			StringVector result = (intPtr == IntPtr.Zero) ? null : new StringVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateDeploymentRequiredTagsRequest_tags_set(this.swigCPtr, StringVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003F8C RID: 16268 RVA: 0x00065A65 File Offset: 0x00063C65
	public UpdateDeploymentRequiredTagsRequest() : this(MothershipApiPINVOKE.new_UpdateDeploymentRequiredTagsRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000588 RID: 1416
	private HandleRef swigCPtr;
}
