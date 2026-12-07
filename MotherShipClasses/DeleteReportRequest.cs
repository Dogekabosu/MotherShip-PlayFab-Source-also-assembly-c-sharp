using System;
using System.Runtime.InteropServices;

// Token: 0x0200008E RID: 142
public class DeleteReportRequest : MothershipRequest
{
	// Token: 0x060006E1 RID: 1761 RVA: 0x00016608 File Offset: 0x00014808
	internal DeleteReportRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteReportRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060006E2 RID: 1762 RVA: 0x00016624 File Offset: 0x00014824
	internal static HandleRef getCPtr(DeleteReportRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060006E3 RID: 1763 RVA: 0x0001663B File Offset: 0x0001483B
	internal static HandleRef swigRelease(DeleteReportRequest obj)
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

	// Token: 0x060006E4 RID: 1764 RVA: 0x00016674 File Offset: 0x00014874
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteReportRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060006E5 RID: 1765 RVA: 0x000166F4 File Offset: 0x000148F4
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.DeleteReportRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700010E RID: 270
	// (get) Token: 0x060006E7 RID: 1767 RVA: 0x0001672F File Offset: 0x0001492F
	// (set) Token: 0x060006E6 RID: 1766 RVA: 0x00016714 File Offset: 0x00014914
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteReportRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteReportRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700010F RID: 271
	// (get) Token: 0x060006E9 RID: 1769 RVA: 0x00016764 File Offset: 0x00014964
	// (set) Token: 0x060006E8 RID: 1768 RVA: 0x00016749 File Offset: 0x00014949
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteReportRequest_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteReportRequest_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000110 RID: 272
	// (get) Token: 0x060006EB RID: 1771 RVA: 0x00016799 File Offset: 0x00014999
	// (set) Token: 0x060006EA RID: 1770 RVA: 0x0001677E File Offset: 0x0001497E
	public string report_id
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteReportRequest_report_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteReportRequest_report_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060006EC RID: 1772 RVA: 0x000167B3 File Offset: 0x000149B3
	public DeleteReportRequest() : this(MothershipApiPINVOKE.new_DeleteReportRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400015B RID: 347
	private HandleRef swigCPtr;
}
