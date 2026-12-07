using System;
using System.Runtime.InteropServices;

// Token: 0x0200019D RID: 413
public class MothershipGetStorefrontResponse : MothershipResponse
{
	// Token: 0x0600309A RID: 12442 RVA: 0x0003F9C8 File Offset: 0x0003DBC8
	internal MothershipGetStorefrontResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.MothershipGetStorefrontResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600309B RID: 12443 RVA: 0x0003F9E4 File Offset: 0x0003DBE4
	internal static HandleRef getCPtr(MothershipGetStorefrontResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600309C RID: 12444 RVA: 0x0003F9FB File Offset: 0x0003DBFB
	internal static HandleRef swigRelease(MothershipGetStorefrontResponse obj)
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

	// Token: 0x0600309D RID: 12445 RVA: 0x0003FA34 File Offset: 0x0003DC34
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipGetStorefrontResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600309E RID: 12446 RVA: 0x0003FAB4 File Offset: 0x0003DCB4
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.MothershipGetStorefrontResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600309F RID: 12447 RVA: 0x0003FAD0 File Offset: 0x0003DCD0
	public static MothershipGetStorefrontResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.MothershipGetStorefrontResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		MothershipGetStorefrontResponse result = (intPtr == IntPtr.Zero) ? null : new MothershipGetStorefrontResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000319 RID: 793
	// (get) Token: 0x060030A1 RID: 12449 RVA: 0x0003FB30 File Offset: 0x0003DD30
	// (set) Token: 0x060030A0 RID: 12448 RVA: 0x0003FB0D File Offset: 0x0003DD0D
	public StorefrontResultsMap Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipGetStorefrontResponse_Results_get(this.swigCPtr);
			StorefrontResultsMap result = (intPtr == IntPtr.Zero) ? null : new StorefrontResultsMap(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipGetStorefrontResponse_Results_set(this.swigCPtr, StorefrontResultsMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060030A2 RID: 12450 RVA: 0x0003FB6D File Offset: 0x0003DD6D
	public MothershipGetStorefrontResponse() : this(MothershipApiPINVOKE.new_MothershipGetStorefrontResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040003AA RID: 938
	private HandleRef swigCPtr;
}
