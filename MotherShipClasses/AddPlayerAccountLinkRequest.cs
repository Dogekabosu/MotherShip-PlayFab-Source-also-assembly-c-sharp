using System;
using System.Runtime.InteropServices;

// Token: 0x0200000A RID: 10
public class AddPlayerAccountLinkRequest : MothershipRequest
{
	// Token: 0x060000CF RID: 207 RVA: 0x00003F44 File Offset: 0x00002144
	internal AddPlayerAccountLinkRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.AddPlayerAccountLinkRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060000D0 RID: 208 RVA: 0x00003F60 File Offset: 0x00002160
	internal static HandleRef getCPtr(AddPlayerAccountLinkRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060000D1 RID: 209 RVA: 0x00003F77 File Offset: 0x00002177
	internal static HandleRef swigRelease(AddPlayerAccountLinkRequest obj)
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

	// Token: 0x060000D2 RID: 210 RVA: 0x00003FB0 File Offset: 0x000021B0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_AddPlayerAccountLinkRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060000D3 RID: 211 RVA: 0x00004030 File Offset: 0x00002230
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.AddPlayerAccountLinkRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000024 RID: 36
	// (get) Token: 0x060000D5 RID: 213 RVA: 0x0000406B File Offset: 0x0000226B
	// (set) Token: 0x060000D4 RID: 212 RVA: 0x00004050 File Offset: 0x00002250
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.AddPlayerAccountLinkRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.AddPlayerAccountLinkRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000025 RID: 37
	// (get) Token: 0x060000D7 RID: 215 RVA: 0x000040A0 File Offset: 0x000022A0
	// (set) Token: 0x060000D6 RID: 214 RVA: 0x00004085 File Offset: 0x00002285
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.AddPlayerAccountLinkRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.AddPlayerAccountLinkRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000026 RID: 38
	// (get) Token: 0x060000D9 RID: 217 RVA: 0x000040D5 File Offset: 0x000022D5
	// (set) Token: 0x060000D8 RID: 216 RVA: 0x000040BA File Offset: 0x000022BA
	public string OtherToken
	{
		get
		{
			string result = MothershipApiPINVOKE.AddPlayerAccountLinkRequest_OtherToken_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.AddPlayerAccountLinkRequest_OtherToken_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000027 RID: 39
	// (get) Token: 0x060000DB RID: 219 RVA: 0x0000410A File Offset: 0x0000230A
	// (set) Token: 0x060000DA RID: 218 RVA: 0x000040EF File Offset: 0x000022EF
	public string TargetPlayer
	{
		get
		{
			string result = MothershipApiPINVOKE.AddPlayerAccountLinkRequest_TargetPlayer_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.AddPlayerAccountLinkRequest_TargetPlayer_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060000DC RID: 220 RVA: 0x00004124 File Offset: 0x00002324
	public AddPlayerAccountLinkRequest() : this(MothershipApiPINVOKE.new_AddPlayerAccountLinkRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400001C RID: 28
	private HandleRef swigCPtr;

	// Token: 0x0400001D RID: 29
	public static readonly string otherToken_name = MothershipApiPINVOKE.AddPlayerAccountLinkRequest_otherToken_name_get();

	// Token: 0x0400001E RID: 30
	public static readonly string targetPlayer_name = MothershipApiPINVOKE.AddPlayerAccountLinkRequest_targetPlayer_name_get();
}
