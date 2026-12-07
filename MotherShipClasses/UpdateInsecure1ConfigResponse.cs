using System;
using System.Runtime.InteropServices;

// Token: 0x0200028F RID: 655
public class UpdateInsecure1ConfigResponse : MothershipResponse
{
	// Token: 0x06004057 RID: 16471 RVA: 0x000680CA File Offset: 0x000662CA
	internal UpdateInsecure1ConfigResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateInsecure1ConfigResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06004058 RID: 16472 RVA: 0x000680E6 File Offset: 0x000662E6
	internal static HandleRef getCPtr(UpdateInsecure1ConfigResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06004059 RID: 16473 RVA: 0x000680FD File Offset: 0x000662FD
	internal static HandleRef swigRelease(UpdateInsecure1ConfigResponse obj)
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

	// Token: 0x0600405A RID: 16474 RVA: 0x00068134 File Offset: 0x00066334
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateInsecure1ConfigResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600405B RID: 16475 RVA: 0x000681B4 File Offset: 0x000663B4
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.UpdateInsecure1ConfigResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600405C RID: 16476 RVA: 0x000681D0 File Offset: 0x000663D0
	public static UpdateInsecure1ConfigResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.UpdateInsecure1ConfigResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		UpdateInsecure1ConfigResponse result = (intPtr == IntPtr.Zero) ? null : new UpdateInsecure1ConfigResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170005DD RID: 1501
	// (get) Token: 0x0600405E RID: 16478 RVA: 0x00068230 File Offset: 0x00066430
	// (set) Token: 0x0600405D RID: 16477 RVA: 0x0006820D File Offset: 0x0006640D
	public MothershipTitleEnvironment env
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.UpdateInsecure1ConfigResponse_env_get(this.swigCPtr);
			MothershipTitleEnvironment result = (intPtr == IntPtr.Zero) ? null : new MothershipTitleEnvironment(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateInsecure1ConfigResponse_env_set(this.swigCPtr, MothershipTitleEnvironment.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600405F RID: 16479 RVA: 0x0006826D File Offset: 0x0006646D
	public UpdateInsecure1ConfigResponse() : this(MothershipApiPINVOKE.new_UpdateInsecure1ConfigResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040005AB RID: 1451
	private HandleRef swigCPtr;
}
