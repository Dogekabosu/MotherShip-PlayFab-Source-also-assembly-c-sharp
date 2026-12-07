using System;
using System.Runtime.InteropServices;

// Token: 0x020000FD RID: 253
public class GetUserDataMetadataRequest : MothershipRequest
{
	// Token: 0x06000B44 RID: 2884 RVA: 0x0002484C File Offset: 0x00022A4C
	internal GetUserDataMetadataRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetUserDataMetadataRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000B45 RID: 2885 RVA: 0x00024868 File Offset: 0x00022A68
	internal static HandleRef getCPtr(GetUserDataMetadataRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000B46 RID: 2886 RVA: 0x0002487F File Offset: 0x00022A7F
	internal static HandleRef swigRelease(GetUserDataMetadataRequest obj)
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

	// Token: 0x06000B47 RID: 2887 RVA: 0x000248B8 File Offset: 0x00022AB8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetUserDataMetadataRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000B48 RID: 2888 RVA: 0x00024938 File Offset: 0x00022B38
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.GetUserDataMetadataRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700018C RID: 396
	// (get) Token: 0x06000B4A RID: 2890 RVA: 0x00024973 File Offset: 0x00022B73
	// (set) Token: 0x06000B49 RID: 2889 RVA: 0x00024958 File Offset: 0x00022B58
	public string title_id
	{
		get
		{
			string userDataMetadataRequest_title_id_get = MothershipApiPINVOKE.GetUserDataMetadataRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return userDataMetadataRequest_title_id_get;
		}
		set
		{
			MothershipApiPINVOKE.GetUserDataMetadataRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700018D RID: 397
	// (get) Token: 0x06000B4C RID: 2892 RVA: 0x000249A8 File Offset: 0x00022BA8
	// (set) Token: 0x06000B4B RID: 2891 RVA: 0x0002498D File Offset: 0x00022B8D
	public string env_id
	{
		get
		{
			string userDataMetadataRequest_env_id_get = MothershipApiPINVOKE.GetUserDataMetadataRequest_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return userDataMetadataRequest_env_id_get;
		}
		set
		{
			MothershipApiPINVOKE.GetUserDataMetadataRequest_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700018E RID: 398
	// (get) Token: 0x06000B4E RID: 2894 RVA: 0x000249DD File Offset: 0x00022BDD
	// (set) Token: 0x06000B4D RID: 2893 RVA: 0x000249C2 File Offset: 0x00022BC2
	public string key_name
	{
		get
		{
			string userDataMetadataRequest_key_name_get = MothershipApiPINVOKE.GetUserDataMetadataRequest_key_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return userDataMetadataRequest_key_name_get;
		}
		set
		{
			MothershipApiPINVOKE.GetUserDataMetadataRequest_key_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700018F RID: 399
	// (get) Token: 0x06000B50 RID: 2896 RVA: 0x00024A12 File Offset: 0x00022C12
	// (set) Token: 0x06000B4F RID: 2895 RVA: 0x000249F7 File Offset: 0x00022BF7
	public string metadata_id
	{
		get
		{
			string userDataMetadataRequest_metadata_id_get = MothershipApiPINVOKE.GetUserDataMetadataRequest_metadata_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return userDataMetadataRequest_metadata_id_get;
		}
		set
		{
			MothershipApiPINVOKE.GetUserDataMetadataRequest_metadata_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000B51 RID: 2897 RVA: 0x00024A2C File Offset: 0x00022C2C
	public GetUserDataMetadataRequest() : this(MothershipApiPINVOKE.new_GetUserDataMetadataRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400025B RID: 603
	private HandleRef swigCPtr;
}
