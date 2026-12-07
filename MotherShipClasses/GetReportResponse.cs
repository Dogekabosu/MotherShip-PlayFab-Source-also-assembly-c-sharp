using System;
using System.Runtime.InteropServices;

// Token: 0x020000E6 RID: 230
public class GetReportResponse : MothershipResponse
{
	// Token: 0x06000A71 RID: 2673 RVA: 0x00021AB2 File Offset: 0x0001FCB2
	internal GetReportResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetReportResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000A72 RID: 2674 RVA: 0x00021ACE File Offset: 0x0001FCCE
	internal static HandleRef getCPtr(GetReportResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000A73 RID: 2675 RVA: 0x00021AE5 File Offset: 0x0001FCE5
	internal static HandleRef swigRelease(GetReportResponse obj)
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

	// Token: 0x06000A74 RID: 2676 RVA: 0x00021B1C File Offset: 0x0001FD1C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetReportResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x1700017D RID: 381
	// (get) Token: 0x06000A76 RID: 2678 RVA: 0x00021BBC File Offset: 0x0001FDBC
	// (set) Token: 0x06000A75 RID: 2677 RVA: 0x00021B9C File Offset: 0x0001FD9C
	public MothershipReportData Report
	{
		get
		{
			IntPtr reportResponse_Report_get = MothershipApiPINVOKE.GetReportResponse_Report_get(this.swigCPtr);
			MothershipReportData result = (reportResponse_Report_get == IntPtr.Zero) ? null : new MothershipReportData(reportResponse_Report_get, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.GetReportResponse_Report_set(this.swigCPtr, MothershipReportData.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000A77 RID: 2679 RVA: 0x00021BF9 File Offset: 0x0001FDF9
	public override bool ParseFromResponseString(string response)
	{
		bool reportResponse_ParseFromResponseString = MothershipApiPINVOKE.GetReportResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return reportResponse_ParseFromResponseString;
	}

	// Token: 0x06000A78 RID: 2680 RVA: 0x00021C14 File Offset: 0x0001FE14
	public static GetReportResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr reportResponse_FromMothershipResponse = MothershipApiPINVOKE.GetReportResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		GetReportResponse result = (reportResponse_FromMothershipResponse == IntPtr.Zero) ? null : new GetReportResponse(reportResponse_FromMothershipResponse, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000A79 RID: 2681 RVA: 0x00021C51 File Offset: 0x0001FE51
	public GetReportResponse() : this(MothershipApiPINVOKE.new_GetReportResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000227 RID: 551
	private HandleRef swigCPtr;
}
