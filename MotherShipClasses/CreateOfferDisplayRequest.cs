using System;
using System.Runtime.InteropServices;

// Token: 0x02000051 RID: 81
public class CreateOfferDisplayRequest : MothershipRequest
{
	// Token: 0x06000448 RID: 1096 RVA: 0x0000E558 File Offset: 0x0000C758
	internal CreateOfferDisplayRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateOfferDisplayRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000449 RID: 1097 RVA: 0x0000E574 File Offset: 0x0000C774
	internal static HandleRef getCPtr(CreateOfferDisplayRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600044A RID: 1098 RVA: 0x0000E58B File Offset: 0x0000C78B
	internal static HandleRef swigRelease(CreateOfferDisplayRequest obj)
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

	// Token: 0x0600044B RID: 1099 RVA: 0x0000E5C4 File Offset: 0x0000C7C4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateOfferDisplayRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600044C RID: 1100 RVA: 0x0000E644 File Offset: 0x0000C844
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.CreateOfferDisplayRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170000A5 RID: 165
	// (get) Token: 0x0600044E RID: 1102 RVA: 0x0000E67F File Offset: 0x0000C87F
	// (set) Token: 0x0600044D RID: 1101 RVA: 0x0000E664 File Offset: 0x0000C864
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateOfferDisplayRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferDisplayRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000A6 RID: 166
	// (get) Token: 0x06000450 RID: 1104 RVA: 0x0000E6B4 File Offset: 0x0000C8B4
	// (set) Token: 0x0600044F RID: 1103 RVA: 0x0000E699 File Offset: 0x0000C899
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateOfferDisplayRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferDisplayRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000A7 RID: 167
	// (get) Token: 0x06000452 RID: 1106 RVA: 0x0000E6E9 File Offset: 0x0000C8E9
	// (set) Token: 0x06000451 RID: 1105 RVA: 0x0000E6CE File Offset: 0x0000C8CE
	public string name
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateOfferDisplayRequest_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferDisplayRequest_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000453 RID: 1107 RVA: 0x0000E703 File Offset: 0x0000C903
	public CreateOfferDisplayRequest() : this(MothershipApiPINVOKE.new_CreateOfferDisplayRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040000D0 RID: 208
	private HandleRef swigCPtr;

	// Token: 0x040000D1 RID: 209
	public static readonly string name_name = MothershipApiPINVOKE.CreateOfferDisplayRequest_name_name_get();
}
