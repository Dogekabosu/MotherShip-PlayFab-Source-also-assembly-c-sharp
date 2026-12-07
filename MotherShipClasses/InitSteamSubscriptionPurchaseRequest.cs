using System;
using System.Runtime.InteropServices;

// Token: 0x02000112 RID: 274
public class InitSteamSubscriptionPurchaseRequest : MothershipRequest
{
	// Token: 0x06000C85 RID: 3205 RVA: 0x00028003 File Offset: 0x00026203
	internal InitSteamSubscriptionPurchaseRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.InitSteamSubscriptionPurchaseRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000C86 RID: 3206 RVA: 0x0002801F File Offset: 0x0002621F
	internal static HandleRef getCPtr(InitSteamSubscriptionPurchaseRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000C87 RID: 3207 RVA: 0x00028036 File Offset: 0x00026236
	internal static HandleRef swigRelease(InitSteamSubscriptionPurchaseRequest obj)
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

	// Token: 0x06000C88 RID: 3208 RVA: 0x00028070 File Offset: 0x00026270
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_InitSteamSubscriptionPurchaseRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x170001B9 RID: 441
	// (get) Token: 0x06000C8A RID: 3210 RVA: 0x0002810B File Offset: 0x0002630B
	// (set) Token: 0x06000C89 RID: 3209 RVA: 0x000280F0 File Offset: 0x000262F0
	public string Sku
	{
		get
		{
			string result = MothershipApiPINVOKE.InitSteamSubscriptionPurchaseRequest_Sku_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.InitSteamSubscriptionPurchaseRequest_Sku_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001BA RID: 442
	// (get) Token: 0x06000C8C RID: 3212 RVA: 0x00028140 File Offset: 0x00026340
	// (set) Token: 0x06000C8B RID: 3211 RVA: 0x00028125 File Offset: 0x00026325
	public int PriceInUSDCents
	{
		get
		{
			int result = MothershipApiPINVOKE.InitSteamSubscriptionPurchaseRequest_PriceInUSDCents_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.InitSteamSubscriptionPurchaseRequest_PriceInUSDCents_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001BB RID: 443
	// (get) Token: 0x06000C8E RID: 3214 RVA: 0x00028175 File Offset: 0x00026375
	// (set) Token: 0x06000C8D RID: 3213 RVA: 0x0002815A File Offset: 0x0002635A
	public int SubscriptionBillingFrequency
	{
		get
		{
			int result = MothershipApiPINVOKE.InitSteamSubscriptionPurchaseRequest_SubscriptionBillingFrequency_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.InitSteamSubscriptionPurchaseRequest_SubscriptionBillingFrequency_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001BC RID: 444
	// (get) Token: 0x06000C90 RID: 3216 RVA: 0x000281AA File Offset: 0x000263AA
	// (set) Token: 0x06000C8F RID: 3215 RVA: 0x0002818F File Offset: 0x0002638F
	public string SubscriptionBillingFrequencyUnit
	{
		get
		{
			string result = MothershipApiPINVOKE.InitSteamSubscriptionPurchaseRequest_SubscriptionBillingFrequencyUnit_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.InitSteamSubscriptionPurchaseRequest_SubscriptionBillingFrequencyUnit_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000C91 RID: 3217 RVA: 0x000281C4 File Offset: 0x000263C4
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.InitSteamSubscriptionPurchaseRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000C92 RID: 3218 RVA: 0x000281E4 File Offset: 0x000263E4
	public InitSteamSubscriptionPurchaseRequest() : this(MothershipApiPINVOKE.new_InitSteamSubscriptionPurchaseRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000283 RID: 643
	private HandleRef swigCPtr;
}
