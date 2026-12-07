using System;
using System.Runtime.InteropServices;

// Token: 0x020002AD RID: 685
public class UpdateSharedGroupDataResponse : MothershipResponse
{
	// Token: 0x0600419B RID: 16795 RVA: 0x0006C031 File Offset: 0x0006A231
	internal UpdateSharedGroupDataResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateSharedGroupDataResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600419C RID: 16796 RVA: 0x0006C04D File Offset: 0x0006A24D
	internal static HandleRef getCPtr(UpdateSharedGroupDataResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600419D RID: 16797 RVA: 0x0006C064 File Offset: 0x0006A264
	internal static HandleRef swigRelease(UpdateSharedGroupDataResponse obj)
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

	// Token: 0x0600419E RID: 16798 RVA: 0x0006C09C File Offset: 0x0006A29C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateSharedGroupDataResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600419F RID: 16799 RVA: 0x0006C11C File Offset: 0x0006A31C
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.UpdateSharedGroupDataResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060041A0 RID: 16800 RVA: 0x0006C138 File Offset: 0x0006A338
	public static UpdateSharedGroupDataResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.UpdateSharedGroupDataResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		UpdateSharedGroupDataResponse result = (intPtr == IntPtr.Zero) ? null : new UpdateSharedGroupDataResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060041A1 RID: 16801 RVA: 0x0006C175 File Offset: 0x0006A375
	public UpdateSharedGroupDataResponse() : this(MothershipApiPINVOKE.new_UpdateSharedGroupDataResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040005EA RID: 1514
	private HandleRef swigCPtr;
}
