using System;
using System.Runtime.InteropServices;

// Token: 0x02000113 RID: 275
public class InitSteamSubscriptionPurchaseResponse : MothershipResponse
{
	// Token: 0x06000C93 RID: 3219 RVA: 0x000281FF File Offset: 0x000263FF
	internal InitSteamSubscriptionPurchaseResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.InitSteamSubscriptionPurchaseResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000C94 RID: 3220 RVA: 0x0002821B File Offset: 0x0002641B
	internal static HandleRef getCPtr(InitSteamSubscriptionPurchaseResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000C95 RID: 3221 RVA: 0x00028232 File Offset: 0x00026432
	internal static HandleRef swigRelease(InitSteamSubscriptionPurchaseResponse obj)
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

	// Token: 0x06000C96 RID: 3222 RVA: 0x0002826C File Offset: 0x0002646C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_InitSteamSubscriptionPurchaseResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x170001BD RID: 445
	// (get) Token: 0x06000C98 RID: 3224 RVA: 0x00028307 File Offset: 0x00026507
	// (set) Token: 0x06000C97 RID: 3223 RVA: 0x000282EC File Offset: 0x000264EC
	public string SteamOrderId
	{
		get
		{
			string result = MothershipApiPINVOKE.InitSteamSubscriptionPurchaseResponse_SteamOrderId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.InitSteamSubscriptionPurchaseResponse_SteamOrderId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001BE RID: 446
	// (get) Token: 0x06000C9A RID: 3226 RVA: 0x0002833C File Offset: 0x0002653C
	// (set) Token: 0x06000C99 RID: 3225 RVA: 0x00028321 File Offset: 0x00026521
	public string SteamTransactionId
	{
		get
		{
			string result = MothershipApiPINVOKE.InitSteamSubscriptionPurchaseResponse_SteamTransactionId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.InitSteamSubscriptionPurchaseResponse_SteamTransactionId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000C9B RID: 3227 RVA: 0x00028356 File Offset: 0x00026556
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.InitSteamSubscriptionPurchaseResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000C9C RID: 3228 RVA: 0x00028374 File Offset: 0x00026574
	public static InitSteamSubscriptionPurchaseResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.InitSteamSubscriptionPurchaseResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		InitSteamSubscriptionPurchaseResponse result = (intPtr == IntPtr.Zero) ? null : new InitSteamSubscriptionPurchaseResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000C9D RID: 3229 RVA: 0x000283B1 File Offset: 0x000265B1
	public InitSteamSubscriptionPurchaseResponse() : this(MothershipApiPINVOKE.new_InitSteamSubscriptionPurchaseResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000284 RID: 644
	private HandleRef swigCPtr;
}
