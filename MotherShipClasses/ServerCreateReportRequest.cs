using System;
using System.Runtime.InteropServices;

// Token: 0x0200021F RID: 543
public class ServerCreateReportRequest : MothershipRequest
{
	// Token: 0x060039F7 RID: 14839 RVA: 0x00057200 File Offset: 0x00055400
	internal ServerCreateReportRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ServerCreateReportRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060039F8 RID: 14840 RVA: 0x0005721C File Offset: 0x0005541C
	internal static HandleRef getCPtr(ServerCreateReportRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060039F9 RID: 14841 RVA: 0x00057233 File Offset: 0x00055433
	internal static HandleRef swigRelease(ServerCreateReportRequest obj)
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

	// Token: 0x060039FA RID: 14842 RVA: 0x0005726C File Offset: 0x0005546C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ServerCreateReportRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060039FB RID: 14843 RVA: 0x000572EC File Offset: 0x000554EC
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.ServerCreateReportRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170004E0 RID: 1248
	// (get) Token: 0x060039FD RID: 14845 RVA: 0x00057327 File Offset: 0x00055527
	// (set) Token: 0x060039FC RID: 14844 RVA: 0x0005730C File Offset: 0x0005550C
	public string reporting_user_id
	{
		get
		{
			string result = MothershipApiPINVOKE.ServerCreateReportRequest_reporting_user_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ServerCreateReportRequest_reporting_user_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004E1 RID: 1249
	// (get) Token: 0x060039FF RID: 14847 RVA: 0x0005735C File Offset: 0x0005555C
	// (set) Token: 0x060039FE RID: 14846 RVA: 0x00057341 File Offset: 0x00055541
	public string reported_user_id
	{
		get
		{
			string result = MothershipApiPINVOKE.ServerCreateReportRequest_reported_user_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ServerCreateReportRequest_reported_user_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004E2 RID: 1250
	// (get) Token: 0x06003A01 RID: 14849 RVA: 0x00057391 File Offset: 0x00055591
	// (set) Token: 0x06003A00 RID: 14848 RVA: 0x00057376 File Offset: 0x00055576
	public int category
	{
		get
		{
			int result = MothershipApiPINVOKE.ServerCreateReportRequest_category_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ServerCreateReportRequest_category_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004E3 RID: 1251
	// (get) Token: 0x06003A03 RID: 14851 RVA: 0x000573C6 File Offset: 0x000555C6
	// (set) Token: 0x06003A02 RID: 14850 RVA: 0x000573AB File Offset: 0x000555AB
	public string platform
	{
		get
		{
			string result = MothershipApiPINVOKE.ServerCreateReportRequest_platform_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ServerCreateReportRequest_platform_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004E4 RID: 1252
	// (get) Token: 0x06003A05 RID: 14853 RVA: 0x000573FB File Offset: 0x000555FB
	// (set) Token: 0x06003A04 RID: 14852 RVA: 0x000573E0 File Offset: 0x000555E0
	public bool modded_client
	{
		get
		{
			bool result = MothershipApiPINVOKE.ServerCreateReportRequest_modded_client_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ServerCreateReportRequest_modded_client_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004E5 RID: 1253
	// (get) Token: 0x06003A07 RID: 14855 RVA: 0x00057430 File Offset: 0x00055630
	// (set) Token: 0x06003A06 RID: 14854 RVA: 0x00057415 File Offset: 0x00055615
	public string metadata
	{
		get
		{
			string result = MothershipApiPINVOKE.ServerCreateReportRequest_metadata_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ServerCreateReportRequest_metadata_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003A08 RID: 14856 RVA: 0x0005744A File Offset: 0x0005564A
	public ServerCreateReportRequest() : this(MothershipApiPINVOKE.new_ServerCreateReportRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040004DF RID: 1247
	private HandleRef swigCPtr;
}
