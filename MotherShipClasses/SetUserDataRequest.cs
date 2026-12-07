using System;
using System.Runtime.InteropServices;

// Token: 0x02000234 RID: 564
public class SetUserDataRequest : MothershipRequestShared
{
	// Token: 0x06003AD3 RID: 15059 RVA: 0x00059EF0 File Offset: 0x000580F0
	internal SetUserDataRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.SetUserDataRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003AD4 RID: 15060 RVA: 0x00059F0C File Offset: 0x0005810C
	internal static HandleRef getCPtr(SetUserDataRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003AD5 RID: 15061 RVA: 0x00059F23 File Offset: 0x00058123
	internal static HandleRef swigRelease(SetUserDataRequest obj)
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

	// Token: 0x06003AD6 RID: 15062 RVA: 0x00059F5C File Offset: 0x0005815C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_SetUserDataRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003AD7 RID: 15063 RVA: 0x00059FDC File Offset: 0x000581DC
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.SetUserDataRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170004FC RID: 1276
	// (get) Token: 0x06003AD9 RID: 15065 RVA: 0x0005A017 File Offset: 0x00058217
	// (set) Token: 0x06003AD8 RID: 15064 RVA: 0x00059FFC File Offset: 0x000581FC
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.SetUserDataRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SetUserDataRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004FD RID: 1277
	// (get) Token: 0x06003ADB RID: 15067 RVA: 0x0005A04C File Offset: 0x0005824C
	// (set) Token: 0x06003ADA RID: 15066 RVA: 0x0005A031 File Offset: 0x00058231
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.SetUserDataRequest_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SetUserDataRequest_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004FE RID: 1278
	// (get) Token: 0x06003ADD RID: 15069 RVA: 0x0005A081 File Offset: 0x00058281
	// (set) Token: 0x06003ADC RID: 15068 RVA: 0x0005A066 File Offset: 0x00058266
	public string user_id
	{
		get
		{
			string result = MothershipApiPINVOKE.SetUserDataRequest_user_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SetUserDataRequest_user_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004FF RID: 1279
	// (get) Token: 0x06003ADF RID: 15071 RVA: 0x0005A0B6 File Offset: 0x000582B6
	// (set) Token: 0x06003ADE RID: 15070 RVA: 0x0005A09B File Offset: 0x0005829B
	public string key_name
	{
		get
		{
			string result = MothershipApiPINVOKE.SetUserDataRequest_key_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SetUserDataRequest_key_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000500 RID: 1280
	// (get) Token: 0x06003AE1 RID: 15073 RVA: 0x0005A0EB File Offset: 0x000582EB
	// (set) Token: 0x06003AE0 RID: 15072 RVA: 0x0005A0D0 File Offset: 0x000582D0
	public string value
	{
		get
		{
			string result = MothershipApiPINVOKE.SetUserDataRequest_value_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SetUserDataRequest_value_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000501 RID: 1281
	// (get) Token: 0x06003AE3 RID: 15075 RVA: 0x0005A120 File Offset: 0x00058320
	// (set) Token: 0x06003AE2 RID: 15074 RVA: 0x0005A105 File Offset: 0x00058305
	public int generation
	{
		get
		{
			int result = MothershipApiPINVOKE.SetUserDataRequest_generation_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SetUserDataRequest_generation_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003AE4 RID: 15076 RVA: 0x0005A13A File Offset: 0x0005833A
	public SetUserDataRequest() : this(MothershipApiPINVOKE.new_SetUserDataRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000512 RID: 1298
	private HandleRef swigCPtr;
}
