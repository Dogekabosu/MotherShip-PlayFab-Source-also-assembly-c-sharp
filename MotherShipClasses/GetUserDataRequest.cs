using System;
using System.Runtime.InteropServices;

// Token: 0x020000FF RID: 255
public class GetUserDataRequest : MothershipRequestShared
{
	// Token: 0x06000B59 RID: 2905 RVA: 0x00024BA8 File Offset: 0x00022DA8
	internal GetUserDataRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetUserDataRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000B5A RID: 2906 RVA: 0x00024BC4 File Offset: 0x00022DC4
	internal static HandleRef getCPtr(GetUserDataRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000B5B RID: 2907 RVA: 0x00024BDB File Offset: 0x00022DDB
	internal static HandleRef swigRelease(GetUserDataRequest obj)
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

	// Token: 0x06000B5C RID: 2908 RVA: 0x00024C14 File Offset: 0x00022E14
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetUserDataRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000B5D RID: 2909 RVA: 0x00024C94 File Offset: 0x00022E94
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.GetUserDataRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000190 RID: 400
	// (get) Token: 0x06000B5F RID: 2911 RVA: 0x00024CCF File Offset: 0x00022ECF
	// (set) Token: 0x06000B5E RID: 2910 RVA: 0x00024CB4 File Offset: 0x00022EB4
	public string title_id
	{
		get
		{
			string userDataRequest_title_id_get = MothershipApiPINVOKE.GetUserDataRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return userDataRequest_title_id_get;
		}
		set
		{
			MothershipApiPINVOKE.GetUserDataRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000191 RID: 401
	// (get) Token: 0x06000B61 RID: 2913 RVA: 0x00024D04 File Offset: 0x00022F04
	// (set) Token: 0x06000B60 RID: 2912 RVA: 0x00024CE9 File Offset: 0x00022EE9
	public string env_id
	{
		get
		{
			string userDataRequest_env_id_get = MothershipApiPINVOKE.GetUserDataRequest_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return userDataRequest_env_id_get;
		}
		set
		{
			MothershipApiPINVOKE.GetUserDataRequest_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000192 RID: 402
	// (get) Token: 0x06000B63 RID: 2915 RVA: 0x00024D39 File Offset: 0x00022F39
	// (set) Token: 0x06000B62 RID: 2914 RVA: 0x00024D1E File Offset: 0x00022F1E
	public string key_name
	{
		get
		{
			string userDataRequest_key_name_get = MothershipApiPINVOKE.GetUserDataRequest_key_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return userDataRequest_key_name_get;
		}
		set
		{
			MothershipApiPINVOKE.GetUserDataRequest_key_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000193 RID: 403
	// (get) Token: 0x06000B65 RID: 2917 RVA: 0x00024D6E File Offset: 0x00022F6E
	// (set) Token: 0x06000B64 RID: 2916 RVA: 0x00024D53 File Offset: 0x00022F53
	public string metadata_id
	{
		get
		{
			string userDataRequest_metadata_id_get = MothershipApiPINVOKE.GetUserDataRequest_metadata_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return userDataRequest_metadata_id_get;
		}
		set
		{
			MothershipApiPINVOKE.GetUserDataRequest_metadata_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000194 RID: 404
	// (get) Token: 0x06000B67 RID: 2919 RVA: 0x00024DA3 File Offset: 0x00022FA3
	// (set) Token: 0x06000B66 RID: 2918 RVA: 0x00024D88 File Offset: 0x00022F88
	public string user_id
	{
		get
		{
			string userDataRequest_user_id_get = MothershipApiPINVOKE.GetUserDataRequest_user_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return userDataRequest_user_id_get;
		}
		set
		{
			MothershipApiPINVOKE.GetUserDataRequest_user_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000B68 RID: 2920 RVA: 0x00024DBD File Offset: 0x00022FBD
	public GetUserDataRequest() : this(MothershipApiPINVOKE.new_GetUserDataRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400025D RID: 605
	private HandleRef swigCPtr;
}
