using System;
using System.Runtime.InteropServices;

// Token: 0x02000199 RID: 409
public class MothershipGetLastTransactionRunRequest : MothershipRequestShared
{
	// Token: 0x0600306F RID: 12399 RVA: 0x0003F2C8 File Offset: 0x0003D4C8
	internal MothershipGetLastTransactionRunRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.MothershipGetLastTransactionRunRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003070 RID: 12400 RVA: 0x0003F2E4 File Offset: 0x0003D4E4
	internal static HandleRef getCPtr(MothershipGetLastTransactionRunRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003071 RID: 12401 RVA: 0x0003F2FB File Offset: 0x0003D4FB
	internal static HandleRef swigRelease(MothershipGetLastTransactionRunRequest obj)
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

	// Token: 0x06003072 RID: 12402 RVA: 0x0003F334 File Offset: 0x0003D534
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipGetLastTransactionRunRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003073 RID: 12403 RVA: 0x0003F3B4 File Offset: 0x0003D5B4
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.MothershipGetLastTransactionRunRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000310 RID: 784
	// (get) Token: 0x06003075 RID: 12405 RVA: 0x0003F3EF File Offset: 0x0003D5EF
	// (set) Token: 0x06003074 RID: 12404 RVA: 0x0003F3D4 File Offset: 0x0003D5D4
	public string transaction_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipGetLastTransactionRunRequest_transaction_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipGetLastTransactionRunRequest_transaction_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000311 RID: 785
	// (get) Token: 0x06003077 RID: 12407 RVA: 0x0003F424 File Offset: 0x0003D624
	// (set) Token: 0x06003076 RID: 12406 RVA: 0x0003F409 File Offset: 0x0003D609
	public string user_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipGetLastTransactionRunRequest_user_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipGetLastTransactionRunRequest_user_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000312 RID: 786
	// (get) Token: 0x06003079 RID: 12409 RVA: 0x0003F459 File Offset: 0x0003D659
	// (set) Token: 0x06003078 RID: 12408 RVA: 0x0003F43E File Offset: 0x0003D63E
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipGetLastTransactionRunRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipGetLastTransactionRunRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000313 RID: 787
	// (get) Token: 0x0600307B RID: 12411 RVA: 0x0003F48E File Offset: 0x0003D68E
	// (set) Token: 0x0600307A RID: 12410 RVA: 0x0003F473 File Offset: 0x0003D673
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipGetLastTransactionRunRequest_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipGetLastTransactionRunRequest_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600307C RID: 12412 RVA: 0x0003F4A8 File Offset: 0x0003D6A8
	public MothershipGetLastTransactionRunRequest() : this(MothershipApiPINVOKE.new_MothershipGetLastTransactionRunRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040003A6 RID: 934
	private HandleRef swigCPtr;
}
