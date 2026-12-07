using System;
using System.Runtime.InteropServices;

// Token: 0x0200027C RID: 636
public class UpdateDeploymentRequiredTagsResponse : MothershipResponse
{
	// Token: 0x06003F8D RID: 16269 RVA: 0x00065A80 File Offset: 0x00063C80
	internal UpdateDeploymentRequiredTagsResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateDeploymentRequiredTagsResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003F8E RID: 16270 RVA: 0x00065A9C File Offset: 0x00063C9C
	internal static HandleRef getCPtr(UpdateDeploymentRequiredTagsResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003F8F RID: 16271 RVA: 0x00065AB3 File Offset: 0x00063CB3
	internal static HandleRef swigRelease(UpdateDeploymentRequiredTagsResponse obj)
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

	// Token: 0x06003F90 RID: 16272 RVA: 0x00065AEC File Offset: 0x00063CEC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateDeploymentRequiredTagsResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003F91 RID: 16273 RVA: 0x00065B6C File Offset: 0x00063D6C
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.UpdateDeploymentRequiredTagsResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003F92 RID: 16274 RVA: 0x00065B88 File Offset: 0x00063D88
	public static UpdateDeploymentRequiredTagsResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.UpdateDeploymentRequiredTagsResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		UpdateDeploymentRequiredTagsResponse result = (intPtr == IntPtr.Zero) ? null : new UpdateDeploymentRequiredTagsResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170005BD RID: 1469
	// (get) Token: 0x06003F94 RID: 16276 RVA: 0x00065BE8 File Offset: 0x00063DE8
	// (set) Token: 0x06003F93 RID: 16275 RVA: 0x00065BC5 File Offset: 0x00063DC5
	public MothershipTitleEnvDeployment deployment
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.UpdateDeploymentRequiredTagsResponse_deployment_get(this.swigCPtr);
			MothershipTitleEnvDeployment result = (intPtr == IntPtr.Zero) ? null : new MothershipTitleEnvDeployment(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateDeploymentRequiredTagsResponse_deployment_set(this.swigCPtr, MothershipTitleEnvDeployment.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003F95 RID: 16277 RVA: 0x00065C25 File Offset: 0x00063E25
	public UpdateDeploymentRequiredTagsResponse() : this(MothershipApiPINVOKE.new_UpdateDeploymentRequiredTagsResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000589 RID: 1417
	private HandleRef swigCPtr;
}
