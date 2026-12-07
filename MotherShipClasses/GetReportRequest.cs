using System;
using System.Runtime.InteropServices;

// Token: 0x020000E5 RID: 229
public class GetReportRequest : MothershipRequest
{
	// Token: 0x06000A65 RID: 2661 RVA: 0x000218EC File Offset: 0x0001FAEC
	internal GetReportRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetReportRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000A66 RID: 2662 RVA: 0x00021908 File Offset: 0x0001FB08
	internal static HandleRef getCPtr(GetReportRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000A67 RID: 2663 RVA: 0x0002191F File Offset: 0x0001FB1F
	internal static HandleRef swigRelease(GetReportRequest obj)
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

	// Token: 0x06000A68 RID: 2664 RVA: 0x00021958 File Offset: 0x0001FB58
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetReportRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000A69 RID: 2665 RVA: 0x000219D8 File Offset: 0x0001FBD8
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.GetReportRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700017A RID: 378
	// (get) Token: 0x06000A6B RID: 2667 RVA: 0x00021A13 File Offset: 0x0001FC13
	// (set) Token: 0x06000A6A RID: 2666 RVA: 0x000219F8 File Offset: 0x0001FBF8
	public string title_id
	{
		get
		{
			string reportRequest_title_id_get = MothershipApiPINVOKE.GetReportRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return reportRequest_title_id_get;
		}
		set
		{
			MothershipApiPINVOKE.GetReportRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700017B RID: 379
	// (get) Token: 0x06000A6D RID: 2669 RVA: 0x00021A48 File Offset: 0x0001FC48
	// (set) Token: 0x06000A6C RID: 2668 RVA: 0x00021A2D File Offset: 0x0001FC2D
	public string env_id
	{
		get
		{
			string reportRequest_env_id_get = MothershipApiPINVOKE.GetReportRequest_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return reportRequest_env_id_get;
		}
		set
		{
			MothershipApiPINVOKE.GetReportRequest_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700017C RID: 380
	// (get) Token: 0x06000A6F RID: 2671 RVA: 0x00021A7D File Offset: 0x0001FC7D
	// (set) Token: 0x06000A6E RID: 2670 RVA: 0x00021A62 File Offset: 0x0001FC62
	public string report_id
	{
		get
		{
			string reportRequest_report_id_get = MothershipApiPINVOKE.GetReportRequest_report_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return reportRequest_report_id_get;
		}
		set
		{
			MothershipApiPINVOKE.GetReportRequest_report_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000A70 RID: 2672 RVA: 0x00021A97 File Offset: 0x0001FC97
	public GetReportRequest() : this(MothershipApiPINVOKE.new_GetReportRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000226 RID: 550
	private HandleRef swigCPtr;
}
