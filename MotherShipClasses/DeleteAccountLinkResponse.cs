using System;
using System.Runtime.InteropServices;

// Token: 0x0200007F RID: 127
public class DeleteAccountLinkResponse : MothershipResponse
{
	// Token: 0x0600063F RID: 1599 RVA: 0x0001456B File Offset: 0x0001276B
	internal DeleteAccountLinkResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteAccountLinkResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000640 RID: 1600 RVA: 0x00014587 File Offset: 0x00012787
	internal static HandleRef getCPtr(DeleteAccountLinkResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000641 RID: 1601 RVA: 0x0001459E File Offset: 0x0001279E
	internal static HandleRef swigRelease(DeleteAccountLinkResponse obj)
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

	// Token: 0x06000642 RID: 1602 RVA: 0x000145D8 File Offset: 0x000127D8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteAccountLinkResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000643 RID: 1603 RVA: 0x00014658 File Offset: 0x00012858
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.DeleteAccountLinkResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000644 RID: 1604 RVA: 0x00014674 File Offset: 0x00012874
	public static DeleteAccountLinkResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.DeleteAccountLinkResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		DeleteAccountLinkResponse result = (intPtr == IntPtr.Zero) ? null : new DeleteAccountLinkResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170000F6 RID: 246
	// (get) Token: 0x06000646 RID: 1606 RVA: 0x000146D4 File Offset: 0x000128D4
	// (set) Token: 0x06000645 RID: 1605 RVA: 0x000146B1 File Offset: 0x000128B1
	public AccountLinksVector Links
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.DeleteAccountLinkResponse_Links_get(this.swigCPtr);
			AccountLinksVector result = (intPtr == IntPtr.Zero) ? null : new AccountLinksVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteAccountLinkResponse_Links_set(this.swigCPtr, AccountLinksVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000647 RID: 1607 RVA: 0x00014711 File Offset: 0x00012911
	public DeleteAccountLinkResponse() : this(MothershipApiPINVOKE.new_DeleteAccountLinkResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000136 RID: 310
	private HandleRef swigCPtr;

	// Token: 0x04000137 RID: 311
	public static readonly string links_name = MothershipApiPINVOKE.DeleteAccountLinkResponse_links_name_get();
}
