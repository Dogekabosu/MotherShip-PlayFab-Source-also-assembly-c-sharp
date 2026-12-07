using System;
using System.Runtime.InteropServices;

// Token: 0x02000144 RID: 324
public class ListOfferBindingsResponse : MothershipResponse
{
	// Token: 0x06000F6C RID: 3948 RVA: 0x00030262 File Offset: 0x0002E462
	internal ListOfferBindingsResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListOfferBindingsResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000F6D RID: 3949 RVA: 0x0003027E File Offset: 0x0002E47E
	internal static HandleRef getCPtr(ListOfferBindingsResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000F6E RID: 3950 RVA: 0x00030295 File Offset: 0x0002E495
	internal static HandleRef swigRelease(ListOfferBindingsResponse obj)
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

	// Token: 0x06000F6F RID: 3951 RVA: 0x000302CC File Offset: 0x0002E4CC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListOfferBindingsResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000F70 RID: 3952 RVA: 0x0003034C File Offset: 0x0002E54C
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.ListOfferBindingsResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000F71 RID: 3953 RVA: 0x00030368 File Offset: 0x0002E568
	public static ListOfferBindingsResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.ListOfferBindingsResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		ListOfferBindingsResponse result = (intPtr == IntPtr.Zero) ? null : new ListOfferBindingsResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700022C RID: 556
	// (get) Token: 0x06000F73 RID: 3955 RVA: 0x000303C8 File Offset: 0x0002E5C8
	// (set) Token: 0x06000F72 RID: 3954 RVA: 0x000303A5 File Offset: 0x0002E5A5
	public OfferBindingVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ListOfferBindingsResponse_Results_get(this.swigCPtr);
			OfferBindingVector result = (intPtr == IntPtr.Zero) ? null : new OfferBindingVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListOfferBindingsResponse_Results_set(this.swigCPtr, OfferBindingVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000F74 RID: 3956 RVA: 0x00030405 File Offset: 0x0002E605
	public ListOfferBindingsResponse() : this(MothershipApiPINVOKE.new_ListOfferBindingsResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040002EF RID: 751
	private HandleRef swigCPtr;

	// Token: 0x040002F0 RID: 752
	public static readonly string Results_name = MothershipApiPINVOKE.ListOfferBindingsResponse_Results_name_get();
}
