using System;
using System.Runtime.InteropServices;

// Token: 0x0200004B RID: 75
public class CreateOfferBindingRequest : MothershipRequest
{
	// Token: 0x060003DA RID: 986 RVA: 0x0000D368 File Offset: 0x0000B568
	internal CreateOfferBindingRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateOfferBindingRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060003DB RID: 987 RVA: 0x0000D384 File Offset: 0x0000B584
	internal static HandleRef getCPtr(CreateOfferBindingRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060003DC RID: 988 RVA: 0x0000D39B File Offset: 0x0000B59B
	internal static HandleRef swigRelease(CreateOfferBindingRequest obj)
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

	// Token: 0x060003DD RID: 989 RVA: 0x0000D3D4 File Offset: 0x0000B5D4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateOfferBindingRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060003DE RID: 990 RVA: 0x0000D454 File Offset: 0x0000B654
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.CreateOfferBindingRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000086 RID: 134
	// (get) Token: 0x060003E0 RID: 992 RVA: 0x0000D48F File Offset: 0x0000B68F
	// (set) Token: 0x060003DF RID: 991 RVA: 0x0000D474 File Offset: 0x0000B674
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateOfferBindingRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferBindingRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000087 RID: 135
	// (get) Token: 0x060003E2 RID: 994 RVA: 0x0000D4C4 File Offset: 0x0000B6C4
	// (set) Token: 0x060003E1 RID: 993 RVA: 0x0000D4A9 File Offset: 0x0000B6A9
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateOfferBindingRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferBindingRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000088 RID: 136
	// (get) Token: 0x060003E4 RID: 996 RVA: 0x0000D4F9 File Offset: 0x0000B6F9
	// (set) Token: 0x060003E3 RID: 995 RVA: 0x0000D4DE File Offset: 0x0000B6DE
	public string deploymentId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateOfferBindingRequest_deploymentId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferBindingRequest_deploymentId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000089 RID: 137
	// (get) Token: 0x060003E6 RID: 998 RVA: 0x0000D52E File Offset: 0x0000B72E
	// (set) Token: 0x060003E5 RID: 997 RVA: 0x0000D513 File Offset: 0x0000B713
	public string offer_display_id
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateOfferBindingRequest_offer_display_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferBindingRequest_offer_display_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700008A RID: 138
	// (get) Token: 0x060003E8 RID: 1000 RVA: 0x0000D563 File Offset: 0x0000B763
	// (set) Token: 0x060003E7 RID: 999 RVA: 0x0000D548 File Offset: 0x0000B748
	public string offer_id
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateOfferBindingRequest_offer_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferBindingRequest_offer_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700008B RID: 139
	// (get) Token: 0x060003EA RID: 1002 RVA: 0x0000D598 File Offset: 0x0000B798
	// (set) Token: 0x060003E9 RID: 1001 RVA: 0x0000D57D File Offset: 0x0000B77D
	public int display_index
	{
		get
		{
			int result = MothershipApiPINVOKE.CreateOfferBindingRequest_display_index_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferBindingRequest_display_index_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060003EB RID: 1003 RVA: 0x0000D5B2 File Offset: 0x0000B7B2
	public CreateOfferBindingRequest() : this(MothershipApiPINVOKE.new_CreateOfferBindingRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040000AA RID: 170
	private HandleRef swigCPtr;

	// Token: 0x040000AB RID: 171
	public static readonly string offer_display_id_name = MothershipApiPINVOKE.CreateOfferBindingRequest_offer_display_id_name_get();

	// Token: 0x040000AC RID: 172
	public static readonly string offer_id_name = MothershipApiPINVOKE.CreateOfferBindingRequest_offer_id_name_get();

	// Token: 0x040000AD RID: 173
	public static readonly string display_index_name = MothershipApiPINVOKE.CreateOfferBindingRequest_display_index_name_get();
}
