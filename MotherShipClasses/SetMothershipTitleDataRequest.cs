using System;
using System.Runtime.InteropServices;

// Token: 0x0200022B RID: 555
public class SetMothershipTitleDataRequest : MothershipRequest
{
	// Token: 0x06003A68 RID: 14952 RVA: 0x00058A30 File Offset: 0x00056C30
	internal SetMothershipTitleDataRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.SetMothershipTitleDataRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003A69 RID: 14953 RVA: 0x00058A4C File Offset: 0x00056C4C
	internal static HandleRef getCPtr(SetMothershipTitleDataRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003A6A RID: 14954 RVA: 0x00058A63 File Offset: 0x00056C63
	internal static HandleRef swigRelease(SetMothershipTitleDataRequest obj)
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

	// Token: 0x06003A6B RID: 14955 RVA: 0x00058A9C File Offset: 0x00056C9C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_SetMothershipTitleDataRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003A6C RID: 14956 RVA: 0x00058B1C File Offset: 0x00056D1C
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.SetMothershipTitleDataRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170004EB RID: 1259
	// (get) Token: 0x06003A6E RID: 14958 RVA: 0x00058B57 File Offset: 0x00056D57
	// (set) Token: 0x06003A6D RID: 14957 RVA: 0x00058B3C File Offset: 0x00056D3C
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.SetMothershipTitleDataRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SetMothershipTitleDataRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004EC RID: 1260
	// (get) Token: 0x06003A70 RID: 14960 RVA: 0x00058B8C File Offset: 0x00056D8C
	// (set) Token: 0x06003A6F RID: 14959 RVA: 0x00058B71 File Offset: 0x00056D71
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.SetMothershipTitleDataRequest_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SetMothershipTitleDataRequest_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004ED RID: 1261
	// (get) Token: 0x06003A72 RID: 14962 RVA: 0x00058BC1 File Offset: 0x00056DC1
	// (set) Token: 0x06003A71 RID: 14961 RVA: 0x00058BA6 File Offset: 0x00056DA6
	public string deployment_id
	{
		get
		{
			string result = MothershipApiPINVOKE.SetMothershipTitleDataRequest_deployment_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SetMothershipTitleDataRequest_deployment_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004EE RID: 1262
	// (get) Token: 0x06003A74 RID: 14964 RVA: 0x00058BF6 File Offset: 0x00056DF6
	// (set) Token: 0x06003A73 RID: 14963 RVA: 0x00058BDB File Offset: 0x00056DDB
	public string key
	{
		get
		{
			string result = MothershipApiPINVOKE.SetMothershipTitleDataRequest_key_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SetMothershipTitleDataRequest_key_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004EF RID: 1263
	// (get) Token: 0x06003A76 RID: 14966 RVA: 0x00058C2B File Offset: 0x00056E2B
	// (set) Token: 0x06003A75 RID: 14965 RVA: 0x00058C10 File Offset: 0x00056E10
	public string data
	{
		get
		{
			string result = MothershipApiPINVOKE.SetMothershipTitleDataRequest_data_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SetMothershipTitleDataRequest_data_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004F0 RID: 1264
	// (get) Token: 0x06003A78 RID: 14968 RVA: 0x00058C60 File Offset: 0x00056E60
	// (set) Token: 0x06003A77 RID: 14967 RVA: 0x00058C45 File Offset: 0x00056E45
	public bool server_only
	{
		get
		{
			bool result = MothershipApiPINVOKE.SetMothershipTitleDataRequest_server_only_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SetMothershipTitleDataRequest_server_only_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003A79 RID: 14969 RVA: 0x00058C7A File Offset: 0x00056E7A
	public SetMothershipTitleDataRequest() : this(MothershipApiPINVOKE.new_SetMothershipTitleDataRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040004FA RID: 1274
	private HandleRef swigCPtr;
}
