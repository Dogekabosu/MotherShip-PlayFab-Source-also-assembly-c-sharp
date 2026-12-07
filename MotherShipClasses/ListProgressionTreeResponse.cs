using System;
using System.Runtime.InteropServices;

// Token: 0x02000153 RID: 339
public class ListProgressionTreeResponse : MothershipResponse
{
	// Token: 0x06001001 RID: 4097 RVA: 0x00031FED File Offset: 0x000301ED
	internal ListProgressionTreeResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListProgressionTreeResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06001002 RID: 4098 RVA: 0x00032009 File Offset: 0x00030209
	internal static HandleRef getCPtr(ListProgressionTreeResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06001003 RID: 4099 RVA: 0x00032020 File Offset: 0x00030220
	internal static HandleRef swigRelease(ListProgressionTreeResponse obj)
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

	// Token: 0x06001004 RID: 4100 RVA: 0x00032058 File Offset: 0x00030258
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListProgressionTreeResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06001005 RID: 4101 RVA: 0x000320D8 File Offset: 0x000302D8
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.ListProgressionTreeResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06001006 RID: 4102 RVA: 0x000320F4 File Offset: 0x000302F4
	public static ListProgressionTreeResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.ListProgressionTreeResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		ListProgressionTreeResponse result = (intPtr == IntPtr.Zero) ? null : new ListProgressionTreeResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700023E RID: 574
	// (get) Token: 0x06001008 RID: 4104 RVA: 0x00032154 File Offset: 0x00030354
	// (set) Token: 0x06001007 RID: 4103 RVA: 0x00032131 File Offset: 0x00030331
	public SWIGTYPE_p_std__vectorT_MothershipApiShared__HydratedProgressionTreeResponse_t Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ListProgressionTreeResponse_Results_get(this.swigCPtr);
			SWIGTYPE_p_std__vectorT_MothershipApiShared__HydratedProgressionTreeResponse_t result = (intPtr == IntPtr.Zero) ? null : new SWIGTYPE_p_std__vectorT_MothershipApiShared__HydratedProgressionTreeResponse_t(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListProgressionTreeResponse_Results_set(this.swigCPtr, SWIGTYPE_p_std__vectorT_MothershipApiShared__HydratedProgressionTreeResponse_t.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06001009 RID: 4105 RVA: 0x00032191 File Offset: 0x00030391
	public ListProgressionTreeResponse() : this(MothershipApiPINVOKE.new_ListProgressionTreeResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000311 RID: 785
	private HandleRef swigCPtr;

	// Token: 0x04000312 RID: 786
	public static readonly string Results_name = MothershipApiPINVOKE.ListProgressionTreeResponse_Results_name_get();
}
