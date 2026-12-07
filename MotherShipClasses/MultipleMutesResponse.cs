using System;
using System.Runtime.InteropServices;

// Token: 0x020001D1 RID: 465
public class MultipleMutesResponse : MothershipResponse
{
	// Token: 0x06003436 RID: 13366 RVA: 0x00048188 File Offset: 0x00046388
	internal MultipleMutesResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.MultipleMutesResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003437 RID: 13367 RVA: 0x000481A4 File Offset: 0x000463A4
	internal static HandleRef getCPtr(MultipleMutesResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003438 RID: 13368 RVA: 0x000481BB File Offset: 0x000463BB
	internal static HandleRef swigRelease(MultipleMutesResponse obj)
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

	// Token: 0x06003439 RID: 13369 RVA: 0x000481F4 File Offset: 0x000463F4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MultipleMutesResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x170003F4 RID: 1012
	// (get) Token: 0x0600343B RID: 13371 RVA: 0x00048294 File Offset: 0x00046494
	// (set) Token: 0x0600343A RID: 13370 RVA: 0x00048274 File Offset: 0x00046474
	public MuteDataVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MultipleMutesResponse_Results_get(this.swigCPtr);
			MuteDataVector result = (intPtr == IntPtr.Zero) ? null : new MuteDataVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MultipleMutesResponse_Results_set(this.swigCPtr, MuteDataVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600343C RID: 13372 RVA: 0x000482D1 File Offset: 0x000464D1
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.MultipleMutesResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600343D RID: 13373 RVA: 0x000482EC File Offset: 0x000464EC
	public static MultipleMutesResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.MultipleMutesResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		MultipleMutesResponse result = (intPtr == IntPtr.Zero) ? null : new MultipleMutesResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600343E RID: 13374 RVA: 0x00048329 File Offset: 0x00046529
	public MultipleMutesResponse() : this(MothershipApiPINVOKE.new_MultipleMutesResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000423 RID: 1059
	private HandleRef swigCPtr;
}
