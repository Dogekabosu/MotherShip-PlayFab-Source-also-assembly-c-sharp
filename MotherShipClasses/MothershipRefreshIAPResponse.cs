using System;
using System.Runtime.InteropServices;

// Token: 0x020001B2 RID: 434
public class MothershipRefreshIAPResponse : MothershipResponse
{
	// Token: 0x060031E3 RID: 12771 RVA: 0x00042B43 File Offset: 0x00040D43
	internal MothershipRefreshIAPResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.MothershipRefreshIAPResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060031E4 RID: 12772 RVA: 0x00042B5F File Offset: 0x00040D5F
	internal static HandleRef getCPtr(MothershipRefreshIAPResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060031E5 RID: 12773 RVA: 0x00042B76 File Offset: 0x00040D76
	internal static HandleRef swigRelease(MothershipRefreshIAPResponse obj)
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

	// Token: 0x060031E6 RID: 12774 RVA: 0x00042BB0 File Offset: 0x00040DB0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipRefreshIAPResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060031E7 RID: 12775 RVA: 0x00042C30 File Offset: 0x00040E30
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.MothershipRefreshIAPResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060031E8 RID: 12776 RVA: 0x00042C4C File Offset: 0x00040E4C
	public static MothershipRefreshIAPResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.MothershipRefreshIAPResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		MothershipRefreshIAPResponse result = (intPtr == IntPtr.Zero) ? null : new MothershipRefreshIAPResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000373 RID: 883
	// (get) Token: 0x060031EA RID: 12778 RVA: 0x00042CA4 File Offset: 0x00040EA4
	// (set) Token: 0x060031E9 RID: 12777 RVA: 0x00042C89 File Offset: 0x00040E89
	public bool NewInventoryChangesAvailable
	{
		get
		{
			bool result = MothershipApiPINVOKE.MothershipRefreshIAPResponse_NewInventoryChangesAvailable_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipRefreshIAPResponse_NewInventoryChangesAvailable_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060031EB RID: 12779 RVA: 0x00042CBE File Offset: 0x00040EBE
	public MothershipRefreshIAPResponse() : this(MothershipApiPINVOKE.new_MothershipRefreshIAPResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040003E8 RID: 1000
	private HandleRef swigCPtr;
}
