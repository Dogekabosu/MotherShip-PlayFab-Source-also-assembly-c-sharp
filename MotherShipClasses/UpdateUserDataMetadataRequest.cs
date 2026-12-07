using System;
using System.Runtime.InteropServices;

// Token: 0x020002BB RID: 699
public class UpdateUserDataMetadataRequest : MothershipRequest
{
	// Token: 0x06004239 RID: 16953 RVA: 0x0006DE28 File Offset: 0x0006C028
	internal UpdateUserDataMetadataRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateUserDataMetadataRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600423A RID: 16954 RVA: 0x0006DE44 File Offset: 0x0006C044
	internal static HandleRef getCPtr(UpdateUserDataMetadataRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600423B RID: 16955 RVA: 0x0006DE5B File Offset: 0x0006C05B
	internal static HandleRef swigRelease(UpdateUserDataMetadataRequest obj)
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

	// Token: 0x0600423C RID: 16956 RVA: 0x0006DE94 File Offset: 0x0006C094
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateUserDataMetadataRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600423D RID: 16957 RVA: 0x0006DF14 File Offset: 0x0006C114
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.UpdateUserDataMetadataRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700062B RID: 1579
	// (get) Token: 0x0600423F RID: 16959 RVA: 0x0006DF4F File Offset: 0x0006C14F
	// (set) Token: 0x0600423E RID: 16958 RVA: 0x0006DF34 File Offset: 0x0006C134
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateUserDataMetadataRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateUserDataMetadataRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700062C RID: 1580
	// (get) Token: 0x06004241 RID: 16961 RVA: 0x0006DF84 File Offset: 0x0006C184
	// (set) Token: 0x06004240 RID: 16960 RVA: 0x0006DF69 File Offset: 0x0006C169
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateUserDataMetadataRequest_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateUserDataMetadataRequest_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700062D RID: 1581
	// (get) Token: 0x06004243 RID: 16963 RVA: 0x0006DFB9 File Offset: 0x0006C1B9
	// (set) Token: 0x06004242 RID: 16962 RVA: 0x0006DF9E File Offset: 0x0006C19E
	public string key_name
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateUserDataMetadataRequest_key_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateUserDataMetadataRequest_key_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700062E RID: 1582
	// (get) Token: 0x06004245 RID: 16965 RVA: 0x0006DFEE File Offset: 0x0006C1EE
	// (set) Token: 0x06004244 RID: 16964 RVA: 0x0006DFD3 File Offset: 0x0006C1D3
	public string metadata_id
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateUserDataMetadataRequest_metadata_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateUserDataMetadataRequest_metadata_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700062F RID: 1583
	// (get) Token: 0x06004247 RID: 16967 RVA: 0x0006E023 File Offset: 0x0006C223
	// (set) Token: 0x06004246 RID: 16966 RVA: 0x0006E008 File Offset: 0x0006C208
	public string key_permissions
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateUserDataMetadataRequest_key_permissions_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateUserDataMetadataRequest_key_permissions_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000630 RID: 1584
	// (get) Token: 0x06004249 RID: 16969 RVA: 0x0006E058 File Offset: 0x0006C258
	// (set) Token: 0x06004248 RID: 16968 RVA: 0x0006E03D File Offset: 0x0006C23D
	public string privacy_notes
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateUserDataMetadataRequest_privacy_notes_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateUserDataMetadataRequest_privacy_notes_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600424A RID: 16970 RVA: 0x0006E072 File Offset: 0x0006C272
	public UpdateUserDataMetadataRequest() : this(MothershipApiPINVOKE.new_UpdateUserDataMetadataRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000607 RID: 1543
	private HandleRef swigCPtr;
}
