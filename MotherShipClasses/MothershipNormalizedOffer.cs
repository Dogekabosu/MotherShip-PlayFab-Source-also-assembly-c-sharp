using System;
using System.Runtime.InteropServices;

// Token: 0x020001A8 RID: 424
public class MothershipNormalizedOffer : IDisposable
{
	// Token: 0x06003130 RID: 12592 RVA: 0x00041028 File Offset: 0x0003F228
	internal MothershipNormalizedOffer(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003131 RID: 12593 RVA: 0x00041044 File Offset: 0x0003F244
	internal static HandleRef getCPtr(MothershipNormalizedOffer obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003132 RID: 12594 RVA: 0x0004105B File Offset: 0x0003F25B
	internal static HandleRef swigRelease(MothershipNormalizedOffer obj)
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

	// Token: 0x06003133 RID: 12595 RVA: 0x00041094 File Offset: 0x0003F294
	~MothershipNormalizedOffer()
	{
		this.Dispose(false);
	}

	// Token: 0x06003134 RID: 12596 RVA: 0x000410C4 File Offset: 0x0003F2C4
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003135 RID: 12597 RVA: 0x000410D4 File Offset: 0x0003F2D4
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipNormalizedOffer(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x17000340 RID: 832
	// (get) Token: 0x06003137 RID: 12599 RVA: 0x0004116C File Offset: 0x0003F36C
	// (set) Token: 0x06003136 RID: 12598 RVA: 0x0004114C File Offset: 0x0003F34C
	public OfferChangesMap RawCredits
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipNormalizedOffer_RawCredits_get(this.swigCPtr);
			OfferChangesMap result = (intPtr == IntPtr.Zero) ? null : new OfferChangesMap(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipNormalizedOffer_RawCredits_set(this.swigCPtr, OfferChangesMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000341 RID: 833
	// (get) Token: 0x06003139 RID: 12601 RVA: 0x000411CC File Offset: 0x0003F3CC
	// (set) Token: 0x06003138 RID: 12600 RVA: 0x000411A9 File Offset: 0x0003F3A9
	public OfferChangesMap RawDebits
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipNormalizedOffer_RawDebits_get(this.swigCPtr);
			OfferChangesMap result = (intPtr == IntPtr.Zero) ? null : new OfferChangesMap(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipNormalizedOffer_RawDebits_set(this.swigCPtr, OfferChangesMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000342 RID: 834
	// (get) Token: 0x0600313B RID: 12603 RVA: 0x0004122C File Offset: 0x0003F42C
	// (set) Token: 0x0600313A RID: 12602 RVA: 0x00041209 File Offset: 0x0003F409
	public OfferChangesMap PersonalCredits
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipNormalizedOffer_PersonalCredits_get(this.swigCPtr);
			OfferChangesMap result = (intPtr == IntPtr.Zero) ? null : new OfferChangesMap(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipNormalizedOffer_PersonalCredits_set(this.swigCPtr, OfferChangesMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000343 RID: 835
	// (get) Token: 0x0600313D RID: 12605 RVA: 0x0004128C File Offset: 0x0003F48C
	// (set) Token: 0x0600313C RID: 12604 RVA: 0x00041269 File Offset: 0x0003F469
	public OfferChangesMap PersonalDebits
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipNormalizedOffer_PersonalDebits_get(this.swigCPtr);
			OfferChangesMap result = (intPtr == IntPtr.Zero) ? null : new OfferChangesMap(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipNormalizedOffer_PersonalDebits_set(this.swigCPtr, OfferChangesMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000344 RID: 836
	// (get) Token: 0x0600313F RID: 12607 RVA: 0x000412E4 File Offset: 0x0003F4E4
	// (set) Token: 0x0600313E RID: 12606 RVA: 0x000412C9 File Offset: 0x0003F4C9
	public bool PurchaseAllowed
	{
		get
		{
			bool result = MothershipApiPINVOKE.MothershipNormalizedOffer_PurchaseAllowed_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipNormalizedOffer_PurchaseAllowed_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000345 RID: 837
	// (get) Token: 0x06003141 RID: 12609 RVA: 0x00041319 File Offset: 0x0003F519
	// (set) Token: 0x06003140 RID: 12608 RVA: 0x000412FE File Offset: 0x0003F4FE
	public string OfferId
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipNormalizedOffer_OfferId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipNormalizedOffer_OfferId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000346 RID: 838
	// (get) Token: 0x06003143 RID: 12611 RVA: 0x0004134E File Offset: 0x0003F54E
	// (set) Token: 0x06003142 RID: 12610 RVA: 0x00041333 File Offset: 0x0003F533
	public string ExternalEntitlementId
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipNormalizedOffer_ExternalEntitlementId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipNormalizedOffer_ExternalEntitlementId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000347 RID: 839
	// (get) Token: 0x06003145 RID: 12613 RVA: 0x00041383 File Offset: 0x0003F583
	// (set) Token: 0x06003144 RID: 12612 RVA: 0x00041368 File Offset: 0x0003F568
	public string ExternalService
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipNormalizedOffer_ExternalService_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipNormalizedOffer_ExternalService_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000348 RID: 840
	// (get) Token: 0x06003147 RID: 12615 RVA: 0x000413B8 File Offset: 0x0003F5B8
	// (set) Token: 0x06003146 RID: 12614 RVA: 0x0004139D File Offset: 0x0003F59D
	public string OfferName
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipNormalizedOffer_OfferName_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipNormalizedOffer_OfferName_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000349 RID: 841
	// (get) Token: 0x06003149 RID: 12617 RVA: 0x000413ED File Offset: 0x0003F5ED
	// (set) Token: 0x06003148 RID: 12616 RVA: 0x000413D2 File Offset: 0x0003F5D2
	public string DisplayName
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipNormalizedOffer_DisplayName_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipNormalizedOffer_DisplayName_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700034A RID: 842
	// (get) Token: 0x0600314B RID: 12619 RVA: 0x00041422 File Offset: 0x0003F622
	// (set) Token: 0x0600314A RID: 12618 RVA: 0x00041407 File Offset: 0x0003F607
	public string DisplayDescription
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipNormalizedOffer_DisplayDescription_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipNormalizedOffer_DisplayDescription_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700034B RID: 843
	// (get) Token: 0x0600314D RID: 12621 RVA: 0x00041457 File Offset: 0x0003F657
	// (set) Token: 0x0600314C RID: 12620 RVA: 0x0004143C File Offset: 0x0003F63C
	public int DisplayIndex
	{
		get
		{
			int result = MothershipApiPINVOKE.MothershipNormalizedOffer_DisplayIndex_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipNormalizedOffer_DisplayIndex_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700034C RID: 844
	// (get) Token: 0x0600314F RID: 12623 RVA: 0x0004148C File Offset: 0x0003F68C
	// (set) Token: 0x0600314E RID: 12622 RVA: 0x00041471 File Offset: 0x0003F671
	public string SubscriptionSku
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipNormalizedOffer_SubscriptionSku_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipNormalizedOffer_SubscriptionSku_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700034D RID: 845
	// (get) Token: 0x06003151 RID: 12625 RVA: 0x000414C8 File Offset: 0x0003F6C8
	// (set) Token: 0x06003150 RID: 12624 RVA: 0x000414A6 File Offset: 0x0003F6A6
	public SubscriptionPricingVector PricingAndTerms
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipNormalizedOffer_PricingAndTerms_get(this.swigCPtr);
			SubscriptionPricingVector result = (intPtr == IntPtr.Zero) ? null : new SubscriptionPricingVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipNormalizedOffer_PricingAndTerms_set(this.swigCPtr, SubscriptionPricingVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003152 RID: 12626 RVA: 0x00041505 File Offset: 0x0003F705
	public bool ParseFromString(string body)
	{
		bool result = MothershipApiPINVOKE.MothershipNormalizedOffer_ParseFromString(this.swigCPtr, body);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003153 RID: 12627 RVA: 0x00041520 File Offset: 0x0003F720
	public MothershipNormalizedOffer() : this(MothershipApiPINVOKE.new_MothershipNormalizedOffer(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040003C7 RID: 967
	private HandleRef swigCPtr;

	// Token: 0x040003C8 RID: 968
	protected bool swigCMemOwn;
}
