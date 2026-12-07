using System;
using System.Runtime.InteropServices;

// Token: 0x02000237 RID: 567
public class SharedGetFileByIdRequest : MothershipRequestShared
{
	// Token: 0x06003B07 RID: 15111 RVA: 0x0005A679 File Offset: 0x00058879
	internal SharedGetFileByIdRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.SharedGetFileByIdRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003B08 RID: 15112 RVA: 0x0005A695 File Offset: 0x00058895
	internal static HandleRef getCPtr(SharedGetFileByIdRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003B09 RID: 15113 RVA: 0x0005A6AC File Offset: 0x000588AC
	internal static HandleRef swigRelease(SharedGetFileByIdRequest obj)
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

	// Token: 0x06003B0A RID: 15114 RVA: 0x0005A6E4 File Offset: 0x000588E4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_SharedGetFileByIdRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003B0B RID: 15115 RVA: 0x0005A764 File Offset: 0x00058964
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.SharedGetFileByIdRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700050C RID: 1292
	// (get) Token: 0x06003B0D RID: 15117 RVA: 0x0005A79F File Offset: 0x0005899F
	// (set) Token: 0x06003B0C RID: 15116 RVA: 0x0005A784 File Offset: 0x00058984
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.SharedGetFileByIdRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SharedGetFileByIdRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700050D RID: 1293
	// (get) Token: 0x06003B0F RID: 15119 RVA: 0x0005A7D4 File Offset: 0x000589D4
	// (set) Token: 0x06003B0E RID: 15118 RVA: 0x0005A7B9 File Offset: 0x000589B9
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.SharedGetFileByIdRequest_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SharedGetFileByIdRequest_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700050E RID: 1294
	// (get) Token: 0x06003B11 RID: 15121 RVA: 0x0005A809 File Offset: 0x00058A09
	// (set) Token: 0x06003B10 RID: 15120 RVA: 0x0005A7EE File Offset: 0x000589EE
	public string deployment_id
	{
		get
		{
			string result = MothershipApiPINVOKE.SharedGetFileByIdRequest_deployment_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SharedGetFileByIdRequest_deployment_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700050F RID: 1295
	// (get) Token: 0x06003B13 RID: 15123 RVA: 0x0005A83E File Offset: 0x00058A3E
	// (set) Token: 0x06003B12 RID: 15122 RVA: 0x0005A823 File Offset: 0x00058A23
	public string file_id
	{
		get
		{
			string result = MothershipApiPINVOKE.SharedGetFileByIdRequest_file_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SharedGetFileByIdRequest_file_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003B14 RID: 15124 RVA: 0x0005A858 File Offset: 0x00058A58
	public SharedGetFileByIdRequest() : this(MothershipApiPINVOKE.new_SharedGetFileByIdRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000515 RID: 1301
	private HandleRef swigCPtr;
}
