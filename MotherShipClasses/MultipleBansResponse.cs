using System;
using System.Runtime.InteropServices;

// Token: 0x020001D0 RID: 464
public class MultipleBansResponse : MothershipResponse
{
	// Token: 0x0600342D RID: 13357 RVA: 0x00047FCC File Offset: 0x000461CC
	internal MultipleBansResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.MultipleBansResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600342E RID: 13358 RVA: 0x00047FE8 File Offset: 0x000461E8
	internal static HandleRef getCPtr(MultipleBansResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600342F RID: 13359 RVA: 0x00047FFF File Offset: 0x000461FF
	internal static HandleRef swigRelease(MultipleBansResponse obj)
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

	// Token: 0x06003430 RID: 13360 RVA: 0x00048038 File Offset: 0x00046238
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MultipleBansResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x170003F3 RID: 1011
	// (get) Token: 0x06003432 RID: 13362 RVA: 0x000480D8 File Offset: 0x000462D8
	// (set) Token: 0x06003431 RID: 13361 RVA: 0x000480B8 File Offset: 0x000462B8
	public MothershipBanDataVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MultipleBansResponse_Results_get(this.swigCPtr);
			MothershipBanDataVector result = (intPtr == IntPtr.Zero) ? null : new MothershipBanDataVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MultipleBansResponse_Results_set(this.swigCPtr, MothershipBanDataVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003433 RID: 13363 RVA: 0x00048115 File Offset: 0x00046315
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.MultipleBansResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003434 RID: 13364 RVA: 0x00048130 File Offset: 0x00046330
	public static MultipleBansResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.MultipleBansResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		MultipleBansResponse result = (intPtr == IntPtr.Zero) ? null : new MultipleBansResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003435 RID: 13365 RVA: 0x0004816D File Offset: 0x0004636D
	public MultipleBansResponse() : this(MothershipApiPINVOKE.new_MultipleBansResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000422 RID: 1058
	private HandleRef swigCPtr;
}
