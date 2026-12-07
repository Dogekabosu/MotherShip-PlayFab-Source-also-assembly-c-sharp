using System;
using System.Runtime.InteropServices;

// Token: 0x02000284 RID: 644
public class UpdateEnvRequiredTagsResponse : MothershipResponse
{
	// Token: 0x06003FDD RID: 16349 RVA: 0x000669EC File Offset: 0x00064BEC
	internal UpdateEnvRequiredTagsResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateEnvRequiredTagsResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003FDE RID: 16350 RVA: 0x00066A08 File Offset: 0x00064C08
	internal static HandleRef getCPtr(UpdateEnvRequiredTagsResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003FDF RID: 16351 RVA: 0x00066A1F File Offset: 0x00064C1F
	internal static HandleRef swigRelease(UpdateEnvRequiredTagsResponse obj)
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

	// Token: 0x06003FE0 RID: 16352 RVA: 0x00066A58 File Offset: 0x00064C58
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateEnvRequiredTagsResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003FE1 RID: 16353 RVA: 0x00066AD8 File Offset: 0x00064CD8
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.UpdateEnvRequiredTagsResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003FE2 RID: 16354 RVA: 0x00066AF4 File Offset: 0x00064CF4
	public static UpdateEnvRequiredTagsResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.UpdateEnvRequiredTagsResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		UpdateEnvRequiredTagsResponse result = (intPtr == IntPtr.Zero) ? null : new UpdateEnvRequiredTagsResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170005C8 RID: 1480
	// (get) Token: 0x06003FE4 RID: 16356 RVA: 0x00066B54 File Offset: 0x00064D54
	// (set) Token: 0x06003FE3 RID: 16355 RVA: 0x00066B31 File Offset: 0x00064D31
	public MothershipTitleEnvironment env
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.UpdateEnvRequiredTagsResponse_env_get(this.swigCPtr);
			MothershipTitleEnvironment result = (intPtr == IntPtr.Zero) ? null : new MothershipTitleEnvironment(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateEnvRequiredTagsResponse_env_set(this.swigCPtr, MothershipTitleEnvironment.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003FE5 RID: 16357 RVA: 0x00066B91 File Offset: 0x00064D91
	public UpdateEnvRequiredTagsResponse() : this(MothershipApiPINVOKE.new_UpdateEnvRequiredTagsResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000597 RID: 1431
	private HandleRef swigCPtr;
}
