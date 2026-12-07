using System;
using System.Runtime.InteropServices;

// Token: 0x02000052 RID: 82
public class CreateOfferDisplayResponse : MothershipResponse
{
	// Token: 0x06000455 RID: 1109 RVA: 0x0000E72A File Offset: 0x0000C92A
	internal CreateOfferDisplayResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateOfferDisplayResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000456 RID: 1110 RVA: 0x0000E746 File Offset: 0x0000C946
	internal static HandleRef getCPtr(CreateOfferDisplayResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000457 RID: 1111 RVA: 0x0000E75D File Offset: 0x0000C95D
	internal static HandleRef swigRelease(CreateOfferDisplayResponse obj)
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

	// Token: 0x06000458 RID: 1112 RVA: 0x0000E794 File Offset: 0x0000C994
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateOfferDisplayResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000459 RID: 1113 RVA: 0x0000E814 File Offset: 0x0000CA14
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.CreateOfferDisplayResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600045A RID: 1114 RVA: 0x0000E830 File Offset: 0x0000CA30
	public static CreateOfferDisplayResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.CreateOfferDisplayResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		CreateOfferDisplayResponse result = (intPtr == IntPtr.Zero) ? null : new CreateOfferDisplayResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170000A8 RID: 168
	// (get) Token: 0x0600045C RID: 1116 RVA: 0x0000E888 File Offset: 0x0000CA88
	// (set) Token: 0x0600045B RID: 1115 RVA: 0x0000E86D File Offset: 0x0000CA6D
	public string offer_display_id
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateOfferDisplayResponse_offer_display_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferDisplayResponse_offer_display_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000A9 RID: 169
	// (get) Token: 0x0600045E RID: 1118 RVA: 0x0000E8BD File Offset: 0x0000CABD
	// (set) Token: 0x0600045D RID: 1117 RVA: 0x0000E8A2 File Offset: 0x0000CAA2
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateOfferDisplayResponse_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferDisplayResponse_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000AA RID: 170
	// (get) Token: 0x06000460 RID: 1120 RVA: 0x0000E8F2 File Offset: 0x0000CAF2
	// (set) Token: 0x0600045F RID: 1119 RVA: 0x0000E8D7 File Offset: 0x0000CAD7
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateOfferDisplayResponse_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferDisplayResponse_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000AB RID: 171
	// (get) Token: 0x06000462 RID: 1122 RVA: 0x0000E927 File Offset: 0x0000CB27
	// (set) Token: 0x06000461 RID: 1121 RVA: 0x0000E90C File Offset: 0x0000CB0C
	public string name
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateOfferDisplayResponse_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferDisplayResponse_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000463 RID: 1123 RVA: 0x0000E941 File Offset: 0x0000CB41
	public CreateOfferDisplayResponse() : this(MothershipApiPINVOKE.new_CreateOfferDisplayResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040000D2 RID: 210
	private HandleRef swigCPtr;

	// Token: 0x040000D3 RID: 211
	public static readonly string offer_display_id_name = MothershipApiPINVOKE.CreateOfferDisplayResponse_offer_display_id_name_get();

	// Token: 0x040000D4 RID: 212
	public static readonly string title_id_name = MothershipApiPINVOKE.CreateOfferDisplayResponse_title_id_name_get();

	// Token: 0x040000D5 RID: 213
	public static readonly string env_id_name = MothershipApiPINVOKE.CreateOfferDisplayResponse_env_id_name_get();

	// Token: 0x040000D6 RID: 214
	public static readonly string name_name = MothershipApiPINVOKE.CreateOfferDisplayResponse_name_name_get();
}
