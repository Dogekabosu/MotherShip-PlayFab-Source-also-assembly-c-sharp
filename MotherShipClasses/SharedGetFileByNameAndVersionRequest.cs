using System;
using System.Runtime.InteropServices;

// Token: 0x02000238 RID: 568
public class SharedGetFileByNameAndVersionRequest : MothershipRequestShared
{
	// Token: 0x06003B15 RID: 15125 RVA: 0x0005A873 File Offset: 0x00058A73
	internal SharedGetFileByNameAndVersionRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.SharedGetFileByNameAndVersionRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003B16 RID: 15126 RVA: 0x0005A88F File Offset: 0x00058A8F
	internal static HandleRef getCPtr(SharedGetFileByNameAndVersionRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003B17 RID: 15127 RVA: 0x0005A8A6 File Offset: 0x00058AA6
	internal static HandleRef swigRelease(SharedGetFileByNameAndVersionRequest obj)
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

	// Token: 0x06003B18 RID: 15128 RVA: 0x0005A8E0 File Offset: 0x00058AE0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_SharedGetFileByNameAndVersionRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003B19 RID: 15129 RVA: 0x0005A960 File Offset: 0x00058B60
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.SharedGetFileByNameAndVersionRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000510 RID: 1296
	// (get) Token: 0x06003B1B RID: 15131 RVA: 0x0005A99B File Offset: 0x00058B9B
	// (set) Token: 0x06003B1A RID: 15130 RVA: 0x0005A980 File Offset: 0x00058B80
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.SharedGetFileByNameAndVersionRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SharedGetFileByNameAndVersionRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000511 RID: 1297
	// (get) Token: 0x06003B1D RID: 15133 RVA: 0x0005A9D0 File Offset: 0x00058BD0
	// (set) Token: 0x06003B1C RID: 15132 RVA: 0x0005A9B5 File Offset: 0x00058BB5
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.SharedGetFileByNameAndVersionRequest_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SharedGetFileByNameAndVersionRequest_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000512 RID: 1298
	// (get) Token: 0x06003B1F RID: 15135 RVA: 0x0005AA05 File Offset: 0x00058C05
	// (set) Token: 0x06003B1E RID: 15134 RVA: 0x0005A9EA File Offset: 0x00058BEA
	public string deployment_id
	{
		get
		{
			string result = MothershipApiPINVOKE.SharedGetFileByNameAndVersionRequest_deployment_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SharedGetFileByNameAndVersionRequest_deployment_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000513 RID: 1299
	// (get) Token: 0x06003B21 RID: 15137 RVA: 0x0005AA3A File Offset: 0x00058C3A
	// (set) Token: 0x06003B20 RID: 15136 RVA: 0x0005AA1F File Offset: 0x00058C1F
	public string file_name
	{
		get
		{
			string result = MothershipApiPINVOKE.SharedGetFileByNameAndVersionRequest_file_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SharedGetFileByNameAndVersionRequest_file_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000514 RID: 1300
	// (get) Token: 0x06003B23 RID: 15139 RVA: 0x0005AA6F File Offset: 0x00058C6F
	// (set) Token: 0x06003B22 RID: 15138 RVA: 0x0005AA54 File Offset: 0x00058C54
	public string file_version
	{
		get
		{
			string result = MothershipApiPINVOKE.SharedGetFileByNameAndVersionRequest_file_version_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SharedGetFileByNameAndVersionRequest_file_version_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003B24 RID: 15140 RVA: 0x0005AA89 File Offset: 0x00058C89
	public SharedGetFileByNameAndVersionRequest() : this(MothershipApiPINVOKE.new_SharedGetFileByNameAndVersionRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000516 RID: 1302
	private HandleRef swigCPtr;
}
