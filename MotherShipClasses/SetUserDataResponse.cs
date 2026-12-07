using System;
using System.Runtime.InteropServices;

// Token: 0x02000235 RID: 565
public class SetUserDataResponse : MothershipResponse
{
	// Token: 0x06003AE5 RID: 15077 RVA: 0x0005A155 File Offset: 0x00058355
	internal SetUserDataResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.SetUserDataResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003AE6 RID: 15078 RVA: 0x0005A171 File Offset: 0x00058371
	internal static HandleRef getCPtr(SetUserDataResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003AE7 RID: 15079 RVA: 0x0005A188 File Offset: 0x00058388
	internal static HandleRef swigRelease(SetUserDataResponse obj)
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

	// Token: 0x06003AE8 RID: 15080 RVA: 0x0005A1C0 File Offset: 0x000583C0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_SetUserDataResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003AE9 RID: 15081 RVA: 0x0005A240 File Offset: 0x00058440
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.SetUserDataResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003AEA RID: 15082 RVA: 0x0005A25C File Offset: 0x0005845C
	public static SetUserDataResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.SetUserDataResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		SetUserDataResponse result = (intPtr == IntPtr.Zero) ? null : new SetUserDataResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000502 RID: 1282
	// (get) Token: 0x06003AEC RID: 15084 RVA: 0x0005A2B4 File Offset: 0x000584B4
	// (set) Token: 0x06003AEB RID: 15083 RVA: 0x0005A299 File Offset: 0x00058499
	public string id
	{
		get
		{
			string result = MothershipApiPINVOKE.SetUserDataResponse_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SetUserDataResponse_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000503 RID: 1283
	// (get) Token: 0x06003AEE RID: 15086 RVA: 0x0005A2E9 File Offset: 0x000584E9
	// (set) Token: 0x06003AED RID: 15085 RVA: 0x0005A2CE File Offset: 0x000584CE
	public string key_name
	{
		get
		{
			string result = MothershipApiPINVOKE.SetUserDataResponse_key_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SetUserDataResponse_key_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000504 RID: 1284
	// (get) Token: 0x06003AF0 RID: 15088 RVA: 0x0005A31E File Offset: 0x0005851E
	// (set) Token: 0x06003AEF RID: 15087 RVA: 0x0005A303 File Offset: 0x00058503
	public string user_id
	{
		get
		{
			string result = MothershipApiPINVOKE.SetUserDataResponse_user_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SetUserDataResponse_user_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000505 RID: 1285
	// (get) Token: 0x06003AF2 RID: 15090 RVA: 0x0005A353 File Offset: 0x00058553
	// (set) Token: 0x06003AF1 RID: 15089 RVA: 0x0005A338 File Offset: 0x00058538
	public int generation
	{
		get
		{
			int result = MothershipApiPINVOKE.SetUserDataResponse_generation_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SetUserDataResponse_generation_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003AF3 RID: 15091 RVA: 0x0005A36D File Offset: 0x0005856D
	public SetUserDataResponse() : this(MothershipApiPINVOKE.new_SetUserDataResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000513 RID: 1299
	private HandleRef swigCPtr;
}
