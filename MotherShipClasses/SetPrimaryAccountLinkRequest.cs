using System;
using System.Runtime.InteropServices;

// Token: 0x0200022E RID: 558
public class SetPrimaryAccountLinkRequest : MothershipRequest
{
	// Token: 0x06003A8C RID: 14988 RVA: 0x000590D4 File Offset: 0x000572D4
	internal SetPrimaryAccountLinkRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.SetPrimaryAccountLinkRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003A8D RID: 14989 RVA: 0x000590F0 File Offset: 0x000572F0
	internal static HandleRef getCPtr(SetPrimaryAccountLinkRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003A8E RID: 14990 RVA: 0x00059107 File Offset: 0x00057307
	internal static HandleRef swigRelease(SetPrimaryAccountLinkRequest obj)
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

	// Token: 0x06003A8F RID: 14991 RVA: 0x00059140 File Offset: 0x00057340
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_SetPrimaryAccountLinkRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003A90 RID: 14992 RVA: 0x000591C0 File Offset: 0x000573C0
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.SetPrimaryAccountLinkRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170004F2 RID: 1266
	// (get) Token: 0x06003A92 RID: 14994 RVA: 0x000591FB File Offset: 0x000573FB
	// (set) Token: 0x06003A91 RID: 14993 RVA: 0x000591E0 File Offset: 0x000573E0
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.SetPrimaryAccountLinkRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SetPrimaryAccountLinkRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004F3 RID: 1267
	// (get) Token: 0x06003A94 RID: 14996 RVA: 0x00059230 File Offset: 0x00057430
	// (set) Token: 0x06003A93 RID: 14995 RVA: 0x00059215 File Offset: 0x00057415
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.SetPrimaryAccountLinkRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SetPrimaryAccountLinkRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004F4 RID: 1268
	// (get) Token: 0x06003A96 RID: 14998 RVA: 0x00059265 File Offset: 0x00057465
	// (set) Token: 0x06003A95 RID: 14997 RVA: 0x0005924A File Offset: 0x0005744A
	public string LinkId
	{
		get
		{
			string result = MothershipApiPINVOKE.SetPrimaryAccountLinkRequest_LinkId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SetPrimaryAccountLinkRequest_LinkId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004F5 RID: 1269
	// (get) Token: 0x06003A98 RID: 15000 RVA: 0x0005929A File Offset: 0x0005749A
	// (set) Token: 0x06003A97 RID: 14999 RVA: 0x0005927F File Offset: 0x0005747F
	public string TargetPlayer
	{
		get
		{
			string result = MothershipApiPINVOKE.SetPrimaryAccountLinkRequest_TargetPlayer_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SetPrimaryAccountLinkRequest_TargetPlayer_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003A99 RID: 15001 RVA: 0x000592B4 File Offset: 0x000574B4
	public SetPrimaryAccountLinkRequest() : this(MothershipApiPINVOKE.new_SetPrimaryAccountLinkRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000500 RID: 1280
	private HandleRef swigCPtr;

	// Token: 0x04000501 RID: 1281
	public static readonly string linkId_name = MothershipApiPINVOKE.SetPrimaryAccountLinkRequest_linkId_name_get();

	// Token: 0x04000502 RID: 1282
	public static readonly string targetPlayer_name = MothershipApiPINVOKE.SetPrimaryAccountLinkRequest_targetPlayer_name_get();
}
