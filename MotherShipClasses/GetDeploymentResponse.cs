using System;
using System.Runtime.InteropServices;

// Token: 0x020000BC RID: 188
public class GetDeploymentResponse : MothershipResponse
{
	// Token: 0x060008DC RID: 2268 RVA: 0x0001C512 File Offset: 0x0001A712
	internal GetDeploymentResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetDeploymentResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060008DD RID: 2269 RVA: 0x0001C52E File Offset: 0x0001A72E
	internal static HandleRef getCPtr(GetDeploymentResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060008DE RID: 2270 RVA: 0x0001C545 File Offset: 0x0001A745
	internal static HandleRef swigRelease(GetDeploymentResponse obj)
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

	// Token: 0x060008DF RID: 2271 RVA: 0x0001C57C File Offset: 0x0001A77C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetDeploymentResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060008E0 RID: 2272 RVA: 0x0001C5FC File Offset: 0x0001A7FC
	public override bool ParseFromResponseString(string response)
	{
		bool deploymentResponse_ParseFromResponseString = MothershipApiPINVOKE.GetDeploymentResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return deploymentResponse_ParseFromResponseString;
	}

	// Token: 0x060008E1 RID: 2273 RVA: 0x0001C618 File Offset: 0x0001A818
	public static GetDeploymentResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr deploymentResponse_FromMothershipResponse = MothershipApiPINVOKE.GetDeploymentResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		GetDeploymentResponse result = (deploymentResponse_FromMothershipResponse == IntPtr.Zero) ? null : new GetDeploymentResponse(deploymentResponse_FromMothershipResponse, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000154 RID: 340
	// (get) Token: 0x060008E3 RID: 2275 RVA: 0x0001C678 File Offset: 0x0001A878
	// (set) Token: 0x060008E2 RID: 2274 RVA: 0x0001C655 File Offset: 0x0001A855
	public MothershipTitleEnvDeployment deployment
	{
		get
		{
			IntPtr deploymentResponse_deployment_get = MothershipApiPINVOKE.GetDeploymentResponse_deployment_get(this.swigCPtr);
			MothershipTitleEnvDeployment result = (deploymentResponse_deployment_get == IntPtr.Zero) ? null : new MothershipTitleEnvDeployment(deploymentResponse_deployment_get, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.GetDeploymentResponse_deployment_set(this.swigCPtr, MothershipTitleEnvDeployment.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060008E4 RID: 2276 RVA: 0x0001C6B5 File Offset: 0x0001A8B5
	public GetDeploymentResponse() : this(MothershipApiPINVOKE.new_GetDeploymentResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040001C3 RID: 451
	private HandleRef swigCPtr;
}
