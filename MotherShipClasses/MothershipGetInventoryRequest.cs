using System;
using System.Runtime.InteropServices;

// Token: 0x02000196 RID: 406
public class MothershipGetInventoryRequest : MothershipRequestShared
{
	// Token: 0x06003051 RID: 12369 RVA: 0x0003ED8D File Offset: 0x0003CF8D
	internal MothershipGetInventoryRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.MothershipGetInventoryRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003052 RID: 12370 RVA: 0x0003EDA9 File Offset: 0x0003CFA9
	internal static HandleRef getCPtr(MothershipGetInventoryRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003053 RID: 12371 RVA: 0x0003EDC0 File Offset: 0x0003CFC0
	internal static HandleRef swigRelease(MothershipGetInventoryRequest obj)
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

	// Token: 0x06003054 RID: 12372 RVA: 0x0003EDF8 File Offset: 0x0003CFF8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipGetInventoryRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x1700030B RID: 779
	// (get) Token: 0x06003056 RID: 12374 RVA: 0x0003EE93 File Offset: 0x0003D093
	// (set) Token: 0x06003055 RID: 12373 RVA: 0x0003EE78 File Offset: 0x0003D078
	public string user_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipGetInventoryRequest_user_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipGetInventoryRequest_user_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700030C RID: 780
	// (get) Token: 0x06003058 RID: 12376 RVA: 0x0003EEC8 File Offset: 0x0003D0C8
	// (set) Token: 0x06003057 RID: 12375 RVA: 0x0003EEAD File Offset: 0x0003D0AD
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipGetInventoryRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipGetInventoryRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700030D RID: 781
	// (get) Token: 0x0600305A RID: 12378 RVA: 0x0003EEFD File Offset: 0x0003D0FD
	// (set) Token: 0x06003059 RID: 12377 RVA: 0x0003EEE2 File Offset: 0x0003D0E2
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipGetInventoryRequest_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipGetInventoryRequest_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600305B RID: 12379 RVA: 0x0003EF17 File Offset: 0x0003D117
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.MothershipGetInventoryRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600305C RID: 12380 RVA: 0x0003EF37 File Offset: 0x0003D137
	public MothershipGetInventoryRequest() : this(MothershipApiPINVOKE.new_MothershipGetInventoryRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040003A3 RID: 931
	private HandleRef swigCPtr;
}
