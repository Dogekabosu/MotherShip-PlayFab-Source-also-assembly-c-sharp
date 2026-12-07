using System;
using System.Runtime.InteropServices;

// Token: 0x0200022F RID: 559
public class SetPrimaryAccountLinkResponse : MothershipResponse
{
	// Token: 0x06003A9B RID: 15003 RVA: 0x000592E5 File Offset: 0x000574E5
	internal SetPrimaryAccountLinkResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.SetPrimaryAccountLinkResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003A9C RID: 15004 RVA: 0x00059301 File Offset: 0x00057501
	internal static HandleRef getCPtr(SetPrimaryAccountLinkResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003A9D RID: 15005 RVA: 0x00059318 File Offset: 0x00057518
	internal static HandleRef swigRelease(SetPrimaryAccountLinkResponse obj)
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

	// Token: 0x06003A9E RID: 15006 RVA: 0x00059350 File Offset: 0x00057550
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_SetPrimaryAccountLinkResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003A9F RID: 15007 RVA: 0x000593D0 File Offset: 0x000575D0
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.SetPrimaryAccountLinkResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003AA0 RID: 15008 RVA: 0x000593EC File Offset: 0x000575EC
	public static SetPrimaryAccountLinkResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.SetPrimaryAccountLinkResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		SetPrimaryAccountLinkResponse result = (intPtr == IntPtr.Zero) ? null : new SetPrimaryAccountLinkResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170004F6 RID: 1270
	// (get) Token: 0x06003AA2 RID: 15010 RVA: 0x0005944C File Offset: 0x0005764C
	// (set) Token: 0x06003AA1 RID: 15009 RVA: 0x00059429 File Offset: 0x00057629
	public AccountLinksVector Links
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.SetPrimaryAccountLinkResponse_Links_get(this.swigCPtr);
			AccountLinksVector result = (intPtr == IntPtr.Zero) ? null : new AccountLinksVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SetPrimaryAccountLinkResponse_Links_set(this.swigCPtr, AccountLinksVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003AA3 RID: 15011 RVA: 0x00059489 File Offset: 0x00057689
	public SetPrimaryAccountLinkResponse() : this(MothershipApiPINVOKE.new_SetPrimaryAccountLinkResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000503 RID: 1283
	private HandleRef swigCPtr;

	// Token: 0x04000504 RID: 1284
	public static readonly string links_name = MothershipApiPINVOKE.SetPrimaryAccountLinkResponse_links_name_get();
}
