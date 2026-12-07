using System;
using System.Runtime.InteropServices;

// Token: 0x02000123 RID: 291
public class ListClientMothershipTitleDataResponse : MothershipResponse
{
	// Token: 0x06000DA2 RID: 3490 RVA: 0x0002AF50 File Offset: 0x00029150
	internal ListClientMothershipTitleDataResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListClientMothershipTitleDataResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000DA3 RID: 3491 RVA: 0x0002AF6C File Offset: 0x0002916C
	internal static HandleRef getCPtr(ListClientMothershipTitleDataResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000DA4 RID: 3492 RVA: 0x0002AF83 File Offset: 0x00029183
	internal static HandleRef swigRelease(ListClientMothershipTitleDataResponse obj)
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

	// Token: 0x06000DA5 RID: 3493 RVA: 0x0002AFBC File Offset: 0x000291BC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListClientMothershipTitleDataResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x170001EC RID: 492
	// (get) Token: 0x06000DA7 RID: 3495 RVA: 0x0002B05C File Offset: 0x0002925C
	// (set) Token: 0x06000DA6 RID: 3494 RVA: 0x0002B03C File Offset: 0x0002923C
	public TitleDataShortVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ListClientMothershipTitleDataResponse_Results_get(this.swigCPtr);
			TitleDataShortVector result = (intPtr == IntPtr.Zero) ? null : new TitleDataShortVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListClientMothershipTitleDataResponse_Results_set(this.swigCPtr, TitleDataShortVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000DA8 RID: 3496 RVA: 0x0002B099 File Offset: 0x00029299
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.ListClientMothershipTitleDataResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000DA9 RID: 3497 RVA: 0x0002B0B4 File Offset: 0x000292B4
	public static ListClientMothershipTitleDataResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.ListClientMothershipTitleDataResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		ListClientMothershipTitleDataResponse result = (intPtr == IntPtr.Zero) ? null : new ListClientMothershipTitleDataResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000DAA RID: 3498 RVA: 0x0002B0F1 File Offset: 0x000292F1
	public ListClientMothershipTitleDataResponse() : this(MothershipApiPINVOKE.new_ListClientMothershipTitleDataResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040002AD RID: 685
	private HandleRef swigCPtr;
}
