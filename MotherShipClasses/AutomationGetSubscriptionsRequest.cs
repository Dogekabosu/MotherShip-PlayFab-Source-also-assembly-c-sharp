using System;
using System.Runtime.InteropServices;

// Token: 0x02000018 RID: 24
public class AutomationGetSubscriptionsRequest : MothershipRequest
{
	// Token: 0x060001AD RID: 429 RVA: 0x000066E4 File Offset: 0x000048E4
	internal AutomationGetSubscriptionsRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.AutomationGetSubscriptionsRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060001AE RID: 430 RVA: 0x00006700 File Offset: 0x00004900
	internal static HandleRef getCPtr(AutomationGetSubscriptionsRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060001AF RID: 431 RVA: 0x00006717 File Offset: 0x00004917
	internal static HandleRef swigRelease(AutomationGetSubscriptionsRequest obj)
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

	// Token: 0x060001B0 RID: 432 RVA: 0x00006750 File Offset: 0x00004950
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_AutomationGetSubscriptionsRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060001B1 RID: 433 RVA: 0x000067D0 File Offset: 0x000049D0
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.AutomationGetSubscriptionsRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700003F RID: 63
	// (get) Token: 0x060001B3 RID: 435 RVA: 0x0000680B File Offset: 0x00004A0B
	// (set) Token: 0x060001B2 RID: 434 RVA: 0x000067F0 File Offset: 0x000049F0
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.AutomationGetSubscriptionsRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.AutomationGetSubscriptionsRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000040 RID: 64
	// (get) Token: 0x060001B5 RID: 437 RVA: 0x00006840 File Offset: 0x00004A40
	// (set) Token: 0x060001B4 RID: 436 RVA: 0x00006825 File Offset: 0x00004A25
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.AutomationGetSubscriptionsRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.AutomationGetSubscriptionsRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000041 RID: 65
	// (get) Token: 0x060001B7 RID: 439 RVA: 0x00006875 File Offset: 0x00004A75
	// (set) Token: 0x060001B6 RID: 438 RVA: 0x0000685A File Offset: 0x00004A5A
	public string mothership_player_id
	{
		get
		{
			string result = MothershipApiPINVOKE.AutomationGetSubscriptionsRequest_mothership_player_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.AutomationGetSubscriptionsRequest_mothership_player_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060001B8 RID: 440 RVA: 0x0000688F File Offset: 0x00004A8F
	public AutomationGetSubscriptionsRequest() : this(MothershipApiPINVOKE.new_AutomationGetSubscriptionsRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400003F RID: 63
	private HandleRef swigCPtr;
}
