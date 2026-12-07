using System;
using System.Runtime.InteropServices;

// Token: 0x0200008F RID: 143
public class DeleteReportResponse : MothershipResponse
{
	// Token: 0x060006ED RID: 1773 RVA: 0x000167CE File Offset: 0x000149CE
	internal DeleteReportResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteReportResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060006EE RID: 1774 RVA: 0x000167EA File Offset: 0x000149EA
	internal static HandleRef getCPtr(DeleteReportResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060006EF RID: 1775 RVA: 0x00016801 File Offset: 0x00014A01
	internal static HandleRef swigRelease(DeleteReportResponse obj)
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

	// Token: 0x060006F0 RID: 1776 RVA: 0x00016838 File Offset: 0x00014A38
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteReportResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x17000111 RID: 273
	// (get) Token: 0x060006F2 RID: 1778 RVA: 0x000168D8 File Offset: 0x00014AD8
	// (set) Token: 0x060006F1 RID: 1777 RVA: 0x000168B8 File Offset: 0x00014AB8
	public MothershipReportData Report
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.DeleteReportResponse_Report_get(this.swigCPtr);
			MothershipReportData result = (intPtr == IntPtr.Zero) ? null : new MothershipReportData(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteReportResponse_Report_set(this.swigCPtr, MothershipReportData.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060006F3 RID: 1779 RVA: 0x00016915 File Offset: 0x00014B15
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.DeleteReportResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060006F4 RID: 1780 RVA: 0x00016930 File Offset: 0x00014B30
	public static DeleteReportResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.DeleteReportResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		DeleteReportResponse result = (intPtr == IntPtr.Zero) ? null : new DeleteReportResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060006F5 RID: 1781 RVA: 0x0001696D File Offset: 0x00014B6D
	public DeleteReportResponse() : this(MothershipApiPINVOKE.new_DeleteReportResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400015C RID: 348
	private HandleRef swigCPtr;
}
