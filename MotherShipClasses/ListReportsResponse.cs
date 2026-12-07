using System;
using System.Runtime.InteropServices;

// Token: 0x02000157 RID: 343
public class ListReportsResponse : MothershipResponse
{
	// Token: 0x0600102D RID: 4141 RVA: 0x00032945 File Offset: 0x00030B45
	internal ListReportsResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListReportsResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600102E RID: 4142 RVA: 0x00032961 File Offset: 0x00030B61
	internal static HandleRef getCPtr(ListReportsResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600102F RID: 4143 RVA: 0x00032978 File Offset: 0x00030B78
	internal static HandleRef swigRelease(ListReportsResponse obj)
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

	// Token: 0x06001030 RID: 4144 RVA: 0x000329B0 File Offset: 0x00030BB0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListReportsResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x17000244 RID: 580
	// (get) Token: 0x06001032 RID: 4146 RVA: 0x00032A50 File Offset: 0x00030C50
	// (set) Token: 0x06001031 RID: 4145 RVA: 0x00032A30 File Offset: 0x00030C30
	public MothershipReportDataVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ListReportsResponse_Results_get(this.swigCPtr);
			MothershipReportDataVector result = (intPtr == IntPtr.Zero) ? null : new MothershipReportDataVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListReportsResponse_Results_set(this.swigCPtr, MothershipReportDataVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06001033 RID: 4147 RVA: 0x00032A8D File Offset: 0x00030C8D
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.ListReportsResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06001034 RID: 4148 RVA: 0x00032AA8 File Offset: 0x00030CA8
	public static ListReportsResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.ListReportsResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		ListReportsResponse result = (intPtr == IntPtr.Zero) ? null : new ListReportsResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06001035 RID: 4149 RVA: 0x00032AE5 File Offset: 0x00030CE5
	public ListReportsResponse() : this(MothershipApiPINVOKE.new_ListReportsResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400031C RID: 796
	private HandleRef swigCPtr;
}
