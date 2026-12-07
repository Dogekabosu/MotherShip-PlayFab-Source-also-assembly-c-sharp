using System;
using System.Runtime.InteropServices;

// Token: 0x0200004C RID: 76
public class CreateOfferBindingResponse : MothershipResponse
{
	// Token: 0x060003ED RID: 1005 RVA: 0x0000D5ED File Offset: 0x0000B7ED
	internal CreateOfferBindingResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateOfferBindingResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060003EE RID: 1006 RVA: 0x0000D609 File Offset: 0x0000B809
	internal static HandleRef getCPtr(CreateOfferBindingResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060003EF RID: 1007 RVA: 0x0000D620 File Offset: 0x0000B820
	internal static HandleRef swigRelease(CreateOfferBindingResponse obj)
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

	// Token: 0x060003F0 RID: 1008 RVA: 0x0000D658 File Offset: 0x0000B858
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateOfferBindingResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060003F1 RID: 1009 RVA: 0x0000D6D8 File Offset: 0x0000B8D8
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.CreateOfferBindingResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060003F2 RID: 1010 RVA: 0x0000D6F4 File Offset: 0x0000B8F4
	public static CreateOfferBindingResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.CreateOfferBindingResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		CreateOfferBindingResponse result = (intPtr == IntPtr.Zero) ? null : new CreateOfferBindingResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700008C RID: 140
	// (get) Token: 0x060003F4 RID: 1012 RVA: 0x0000D74C File Offset: 0x0000B94C
	// (set) Token: 0x060003F3 RID: 1011 RVA: 0x0000D731 File Offset: 0x0000B931
	public string offer_binding_id
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateOfferBindingResponse_offer_binding_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferBindingResponse_offer_binding_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700008D RID: 141
	// (get) Token: 0x060003F6 RID: 1014 RVA: 0x0000D781 File Offset: 0x0000B981
	// (set) Token: 0x060003F5 RID: 1013 RVA: 0x0000D766 File Offset: 0x0000B966
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateOfferBindingResponse_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferBindingResponse_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700008E RID: 142
	// (get) Token: 0x060003F8 RID: 1016 RVA: 0x0000D7B6 File Offset: 0x0000B9B6
	// (set) Token: 0x060003F7 RID: 1015 RVA: 0x0000D79B File Offset: 0x0000B99B
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateOfferBindingResponse_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferBindingResponse_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700008F RID: 143
	// (get) Token: 0x060003FA RID: 1018 RVA: 0x0000D7EB File Offset: 0x0000B9EB
	// (set) Token: 0x060003F9 RID: 1017 RVA: 0x0000D7D0 File Offset: 0x0000B9D0
	public string deployment_id
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateOfferBindingResponse_deployment_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferBindingResponse_deployment_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000090 RID: 144
	// (get) Token: 0x060003FC RID: 1020 RVA: 0x0000D820 File Offset: 0x0000BA20
	// (set) Token: 0x060003FB RID: 1019 RVA: 0x0000D805 File Offset: 0x0000BA05
	public string offer_display_id
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateOfferBindingResponse_offer_display_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferBindingResponse_offer_display_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000091 RID: 145
	// (get) Token: 0x060003FE RID: 1022 RVA: 0x0000D855 File Offset: 0x0000BA55
	// (set) Token: 0x060003FD RID: 1021 RVA: 0x0000D83A File Offset: 0x0000BA3A
	public string offer_id
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateOfferBindingResponse_offer_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferBindingResponse_offer_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000092 RID: 146
	// (get) Token: 0x06000400 RID: 1024 RVA: 0x0000D88A File Offset: 0x0000BA8A
	// (set) Token: 0x060003FF RID: 1023 RVA: 0x0000D86F File Offset: 0x0000BA6F
	public bool committed
	{
		get
		{
			bool result = MothershipApiPINVOKE.CreateOfferBindingResponse_committed_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferBindingResponse_committed_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000093 RID: 147
	// (get) Token: 0x06000402 RID: 1026 RVA: 0x0000D8BF File Offset: 0x0000BABF
	// (set) Token: 0x06000401 RID: 1025 RVA: 0x0000D8A4 File Offset: 0x0000BAA4
	public int display_index
	{
		get
		{
			int result = MothershipApiPINVOKE.CreateOfferBindingResponse_display_index_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferBindingResponse_display_index_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000403 RID: 1027 RVA: 0x0000D8D9 File Offset: 0x0000BAD9
	public CreateOfferBindingResponse() : this(MothershipApiPINVOKE.new_CreateOfferBindingResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040000AE RID: 174
	private HandleRef swigCPtr;

	// Token: 0x040000AF RID: 175
	public static readonly string offer_binding_id_name = MothershipApiPINVOKE.CreateOfferBindingResponse_offer_binding_id_name_get();

	// Token: 0x040000B0 RID: 176
	public static readonly string title_id_name = MothershipApiPINVOKE.CreateOfferBindingResponse_title_id_name_get();

	// Token: 0x040000B1 RID: 177
	public static readonly string env_id_name = MothershipApiPINVOKE.CreateOfferBindingResponse_env_id_name_get();

	// Token: 0x040000B2 RID: 178
	public static readonly string deployment_id_name = MothershipApiPINVOKE.CreateOfferBindingResponse_deployment_id_name_get();

	// Token: 0x040000B3 RID: 179
	public static readonly string offer_display_id_name = MothershipApiPINVOKE.CreateOfferBindingResponse_offer_display_id_name_get();

	// Token: 0x040000B4 RID: 180
	public static readonly string offer_id_name = MothershipApiPINVOKE.CreateOfferBindingResponse_offer_id_name_get();

	// Token: 0x040000B5 RID: 181
	public static readonly string committed_name = MothershipApiPINVOKE.CreateOfferBindingResponse_committed_name_get();

	// Token: 0x040000B6 RID: 182
	public static readonly string display_index_name = MothershipApiPINVOKE.CreateOfferBindingResponse_display_index_name_get();
}
