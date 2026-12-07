using System;
using System.Runtime.InteropServices;

// Token: 0x020000B3 RID: 179
public class FinalizeSteamSubscriptionPurchaseResponse : MothershipResponse
{
	// Token: 0x0600083D RID: 2109 RVA: 0x0001AB3C File Offset: 0x00018D3C
	internal FinalizeSteamSubscriptionPurchaseResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.FinalizeSteamSubscriptionPurchaseResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600083E RID: 2110 RVA: 0x0001AB58 File Offset: 0x00018D58
	internal static HandleRef getCPtr(FinalizeSteamSubscriptionPurchaseResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600083F RID: 2111 RVA: 0x0001AB6F File Offset: 0x00018D6F
	internal static HandleRef swigRelease(FinalizeSteamSubscriptionPurchaseResponse obj)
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

	// Token: 0x06000840 RID: 2112 RVA: 0x0001ABA8 File Offset: 0x00018DA8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_FinalizeSteamSubscriptionPurchaseResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x17000135 RID: 309
	// (get) Token: 0x06000842 RID: 2114 RVA: 0x0001AC43 File Offset: 0x00018E43
	// (set) Token: 0x06000841 RID: 2113 RVA: 0x0001AC28 File Offset: 0x00018E28
	public string SteamOrderId
	{
		get
		{
			string result = MothershipApiPINVOKE.FinalizeSteamSubscriptionPurchaseResponse_SteamOrderId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.FinalizeSteamSubscriptionPurchaseResponse_SteamOrderId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000136 RID: 310
	// (get) Token: 0x06000844 RID: 2116 RVA: 0x0001AC78 File Offset: 0x00018E78
	// (set) Token: 0x06000843 RID: 2115 RVA: 0x0001AC5D File Offset: 0x00018E5D
	public string SteamTransactionId
	{
		get
		{
			string result = MothershipApiPINVOKE.FinalizeSteamSubscriptionPurchaseResponse_SteamTransactionId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.FinalizeSteamSubscriptionPurchaseResponse_SteamTransactionId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000845 RID: 2117 RVA: 0x0001AC92 File Offset: 0x00018E92
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.FinalizeSteamSubscriptionPurchaseResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000846 RID: 2118 RVA: 0x0001ACB0 File Offset: 0x00018EB0
	public static FinalizeSteamSubscriptionPurchaseResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.FinalizeSteamSubscriptionPurchaseResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		FinalizeSteamSubscriptionPurchaseResponse result = (intPtr == IntPtr.Zero) ? null : new FinalizeSteamSubscriptionPurchaseResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000847 RID: 2119 RVA: 0x0001ACED File Offset: 0x00018EED
	public FinalizeSteamSubscriptionPurchaseResponse() : this(MothershipApiPINVOKE.new_FinalizeSteamSubscriptionPurchaseResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040001A1 RID: 417
	private HandleRef swigCPtr;
}
