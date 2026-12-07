using System;
using System.Runtime.InteropServices;

// Token: 0x020001BA RID: 442
public class MothershipRunTransactionRequest : MothershipRequestShared
{
	// Token: 0x0600327E RID: 12926 RVA: 0x00044197 File Offset: 0x00042397
	internal MothershipRunTransactionRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.MothershipRunTransactionRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600327F RID: 12927 RVA: 0x000441B3 File Offset: 0x000423B3
	internal static HandleRef getCPtr(MothershipRunTransactionRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003280 RID: 12928 RVA: 0x000441CA File Offset: 0x000423CA
	internal static HandleRef swigRelease(MothershipRunTransactionRequest obj)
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

	// Token: 0x06003281 RID: 12929 RVA: 0x00044204 File Offset: 0x00042404
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipRunTransactionRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003282 RID: 12930 RVA: 0x00044284 File Offset: 0x00042484
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.MothershipRunTransactionRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000397 RID: 919
	// (get) Token: 0x06003284 RID: 12932 RVA: 0x000442BF File Offset: 0x000424BF
	// (set) Token: 0x06003283 RID: 12931 RVA: 0x000442A4 File Offset: 0x000424A4
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipRunTransactionRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipRunTransactionRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000398 RID: 920
	// (get) Token: 0x06003286 RID: 12934 RVA: 0x000442F4 File Offset: 0x000424F4
	// (set) Token: 0x06003285 RID: 12933 RVA: 0x000442D9 File Offset: 0x000424D9
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipRunTransactionRequest_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipRunTransactionRequest_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000399 RID: 921
	// (get) Token: 0x06003288 RID: 12936 RVA: 0x00044329 File Offset: 0x00042529
	// (set) Token: 0x06003287 RID: 12935 RVA: 0x0004430E File Offset: 0x0004250E
	public string transaction_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipRunTransactionRequest_transaction_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipRunTransactionRequest_transaction_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700039A RID: 922
	// (get) Token: 0x0600328A RID: 12938 RVA: 0x0004435E File Offset: 0x0004255E
	// (set) Token: 0x06003289 RID: 12937 RVA: 0x00044343 File Offset: 0x00042543
	public string user_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipRunTransactionRequest_user_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipRunTransactionRequest_user_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700039B RID: 923
	// (get) Token: 0x0600328C RID: 12940 RVA: 0x00044393 File Offset: 0x00042593
	// (set) Token: 0x0600328B RID: 12939 RVA: 0x00044378 File Offset: 0x00042578
	public string ref_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipRunTransactionRequest_ref_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipRunTransactionRequest_ref_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700039C RID: 924
	// (get) Token: 0x0600328E RID: 12942 RVA: 0x000443C8 File Offset: 0x000425C8
	// (set) Token: 0x0600328D RID: 12941 RVA: 0x000443AD File Offset: 0x000425AD
	public string external_service_name
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipRunTransactionRequest_external_service_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipRunTransactionRequest_external_service_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600328F RID: 12943 RVA: 0x000443E2 File Offset: 0x000425E2
	public MothershipRunTransactionRequest() : this(MothershipApiPINVOKE.new_MothershipRunTransactionRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040003F5 RID: 1013
	private HandleRef swigCPtr;
}
