using System;
using System.Runtime.InteropServices;

// Token: 0x02000191 RID: 401
public class MothershipConsumeConsumableResponse : MothershipResponse
{
	// Token: 0x06002FED RID: 12269 RVA: 0x0003E02B File Offset: 0x0003C22B
	internal MothershipConsumeConsumableResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.MothershipConsumeConsumableResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06002FEE RID: 12270 RVA: 0x0003E047 File Offset: 0x0003C247
	internal static HandleRef getCPtr(MothershipConsumeConsumableResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06002FEF RID: 12271 RVA: 0x0003E05E File Offset: 0x0003C25E
	internal static HandleRef swigRelease(MothershipConsumeConsumableResponse obj)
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

	// Token: 0x06002FF0 RID: 12272 RVA: 0x0003E098 File Offset: 0x0003C298
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipConsumeConsumableResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x170002EF RID: 751
	// (get) Token: 0x06002FF2 RID: 12274 RVA: 0x0003E138 File Offset: 0x0003C338
	// (set) Token: 0x06002FF1 RID: 12273 RVA: 0x0003E118 File Offset: 0x0003C318
	public MothershipEntitlementCatalogItem Entitlement
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipConsumeConsumableResponse_Entitlement_get(this.swigCPtr);
			MothershipEntitlementCatalogItem result = (intPtr == IntPtr.Zero) ? null : new MothershipEntitlementCatalogItem(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipConsumeConsumableResponse_Entitlement_set(this.swigCPtr, MothershipEntitlementCatalogItem.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002F0 RID: 752
	// (get) Token: 0x06002FF4 RID: 12276 RVA: 0x0003E190 File Offset: 0x0003C390
	// (set) Token: 0x06002FF3 RID: 12275 RVA: 0x0003E175 File Offset: 0x0003C375
	public int NewQuantity
	{
		get
		{
			int result = MothershipApiPINVOKE.MothershipConsumeConsumableResponse_NewQuantity_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipConsumeConsumableResponse_NewQuantity_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06002FF5 RID: 12277 RVA: 0x0003E1AA File Offset: 0x0003C3AA
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.MothershipConsumeConsumableResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002FF6 RID: 12278 RVA: 0x0003E1C8 File Offset: 0x0003C3C8
	public static MothershipConsumeConsumableResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.MothershipConsumeConsumableResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		MothershipConsumeConsumableResponse result = (intPtr == IntPtr.Zero) ? null : new MothershipConsumeConsumableResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002FF7 RID: 12279 RVA: 0x0003E205 File Offset: 0x0003C405
	public MothershipConsumeConsumableResponse() : this(MothershipApiPINVOKE.new_MothershipConsumeConsumableResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400039A RID: 922
	private HandleRef swigCPtr;
}
