using System;
using System.Runtime.InteropServices;

// Token: 0x0200014A RID: 330
public class ListOffersDisplayResponse : MothershipResponse
{
	// Token: 0x06000FA6 RID: 4006 RVA: 0x00030E21 File Offset: 0x0002F021
	internal ListOffersDisplayResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListOffersDisplayResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000FA7 RID: 4007 RVA: 0x00030E3D File Offset: 0x0002F03D
	internal static HandleRef getCPtr(ListOffersDisplayResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000FA8 RID: 4008 RVA: 0x00030E54 File Offset: 0x0002F054
	internal static HandleRef swigRelease(ListOffersDisplayResponse obj)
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

	// Token: 0x06000FA9 RID: 4009 RVA: 0x00030E8C File Offset: 0x0002F08C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListOffersDisplayResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000FAA RID: 4010 RVA: 0x00030F0C File Offset: 0x0002F10C
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.ListOffersDisplayResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000FAB RID: 4011 RVA: 0x00030F28 File Offset: 0x0002F128
	public static ListOffersDisplayResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.ListOffersDisplayResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		ListOffersDisplayResponse result = (intPtr == IntPtr.Zero) ? null : new ListOffersDisplayResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000232 RID: 562
	// (get) Token: 0x06000FAD RID: 4013 RVA: 0x00030F88 File Offset: 0x0002F188
	// (set) Token: 0x06000FAC RID: 4012 RVA: 0x00030F65 File Offset: 0x0002F165
	public OfferDisplayVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ListOffersDisplayResponse_Results_get(this.swigCPtr);
			OfferDisplayVector result = (intPtr == IntPtr.Zero) ? null : new OfferDisplayVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListOffersDisplayResponse_Results_set(this.swigCPtr, OfferDisplayVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000FAE RID: 4014 RVA: 0x00030FC5 File Offset: 0x0002F1C5
	public ListOffersDisplayResponse() : this(MothershipApiPINVOKE.new_ListOffersDisplayResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040002FD RID: 765
	private HandleRef swigCPtr;

	// Token: 0x040002FE RID: 766
	public static readonly string Results_name = MothershipApiPINVOKE.ListOffersDisplayResponse_Results_name_get();
}
