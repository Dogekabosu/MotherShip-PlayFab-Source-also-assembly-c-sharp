using System;
using System.Runtime.InteropServices;

// Token: 0x02000060 RID: 96
public class CreateReportRequest : MothershipRequest
{
	// Token: 0x060004FA RID: 1274 RVA: 0x00010760 File Offset: 0x0000E960
	internal CreateReportRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateReportRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060004FB RID: 1275 RVA: 0x0001077C File Offset: 0x0000E97C
	internal static HandleRef getCPtr(CreateReportRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060004FC RID: 1276 RVA: 0x00010793 File Offset: 0x0000E993
	internal static HandleRef swigRelease(CreateReportRequest obj)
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

	// Token: 0x060004FD RID: 1277 RVA: 0x000107CC File Offset: 0x0000E9CC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateReportRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060004FE RID: 1278 RVA: 0x0001084C File Offset: 0x0000EA4C
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.CreateReportRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170000C5 RID: 197
	// (get) Token: 0x06000500 RID: 1280 RVA: 0x00010887 File Offset: 0x0000EA87
	// (set) Token: 0x060004FF RID: 1279 RVA: 0x0001086C File Offset: 0x0000EA6C
	public string reported_user_id
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateReportRequest_reported_user_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateReportRequest_reported_user_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000C6 RID: 198
	// (get) Token: 0x06000502 RID: 1282 RVA: 0x000108BC File Offset: 0x0000EABC
	// (set) Token: 0x06000501 RID: 1281 RVA: 0x000108A1 File Offset: 0x0000EAA1
	public int category
	{
		get
		{
			int result = MothershipApiPINVOKE.CreateReportRequest_category_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateReportRequest_category_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000C7 RID: 199
	// (get) Token: 0x06000504 RID: 1284 RVA: 0x000108F1 File Offset: 0x0000EAF1
	// (set) Token: 0x06000503 RID: 1283 RVA: 0x000108D6 File Offset: 0x0000EAD6
	public string platform
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateReportRequest_platform_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateReportRequest_platform_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000C8 RID: 200
	// (get) Token: 0x06000506 RID: 1286 RVA: 0x00010926 File Offset: 0x0000EB26
	// (set) Token: 0x06000505 RID: 1285 RVA: 0x0001090B File Offset: 0x0000EB0B
	public bool modded_client
	{
		get
		{
			bool result = MothershipApiPINVOKE.CreateReportRequest_modded_client_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateReportRequest_modded_client_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000C9 RID: 201
	// (get) Token: 0x06000508 RID: 1288 RVA: 0x0001095B File Offset: 0x0000EB5B
	// (set) Token: 0x06000507 RID: 1287 RVA: 0x00010940 File Offset: 0x0000EB40
	public string metadata
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateReportRequest_metadata_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateReportRequest_metadata_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000509 RID: 1289 RVA: 0x00010975 File Offset: 0x0000EB75
	public CreateReportRequest() : this(MothershipApiPINVOKE.new_CreateReportRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040000F9 RID: 249
	private HandleRef swigCPtr;
}
