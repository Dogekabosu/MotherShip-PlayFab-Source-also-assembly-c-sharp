using System;
using System.Runtime.InteropServices;

// Token: 0x0200003F RID: 63
public class CreateDeploymentResponse : MothershipResponse
{
	// Token: 0x0600035F RID: 863 RVA: 0x0000BB2F File Offset: 0x00009D2F
	internal CreateDeploymentResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateDeploymentResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000360 RID: 864 RVA: 0x0000BB4B File Offset: 0x00009D4B
	internal static HandleRef getCPtr(CreateDeploymentResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000361 RID: 865 RVA: 0x0000BB62 File Offset: 0x00009D62
	internal static HandleRef swigRelease(CreateDeploymentResponse obj)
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

	// Token: 0x06000362 RID: 866 RVA: 0x0000BB9C File Offset: 0x00009D9C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateDeploymentResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000363 RID: 867 RVA: 0x0000BC1C File Offset: 0x00009E1C
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.CreateDeploymentResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000364 RID: 868 RVA: 0x0000BC38 File Offset: 0x00009E38
	public static CreateDeploymentResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.CreateDeploymentResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		CreateDeploymentResponse result = (intPtr == IntPtr.Zero) ? null : new CreateDeploymentResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000075 RID: 117
	// (get) Token: 0x06000366 RID: 870 RVA: 0x0000BC98 File Offset: 0x00009E98
	// (set) Token: 0x06000365 RID: 869 RVA: 0x0000BC75 File Offset: 0x00009E75
	public MothershipTitleEnvDeployment deployment
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.CreateDeploymentResponse_deployment_get(this.swigCPtr);
			MothershipTitleEnvDeployment result = (intPtr == IntPtr.Zero) ? null : new MothershipTitleEnvDeployment(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateDeploymentResponse_deployment_set(this.swigCPtr, MothershipTitleEnvDeployment.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000367 RID: 871 RVA: 0x0000BCD5 File Offset: 0x00009ED5
	public CreateDeploymentResponse() : this(MothershipApiPINVOKE.new_CreateDeploymentResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000092 RID: 146
	private HandleRef swigCPtr;
}
