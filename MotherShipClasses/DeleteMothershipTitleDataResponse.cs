using System;
using System.Runtime.InteropServices;

// Token: 0x02000082 RID: 130
public class DeleteMothershipTitleDataResponse : MothershipResponse
{
	// Token: 0x06000660 RID: 1632 RVA: 0x00014BB7 File Offset: 0x00012DB7
	internal DeleteMothershipTitleDataResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteMothershipTitleDataResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000661 RID: 1633 RVA: 0x00014BD3 File Offset: 0x00012DD3
	internal static HandleRef getCPtr(DeleteMothershipTitleDataResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000662 RID: 1634 RVA: 0x00014BEA File Offset: 0x00012DEA
	internal static HandleRef swigRelease(DeleteMothershipTitleDataResponse obj)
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

	// Token: 0x06000663 RID: 1635 RVA: 0x00014C24 File Offset: 0x00012E24
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteMothershipTitleDataResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x170000FB RID: 251
	// (get) Token: 0x06000665 RID: 1637 RVA: 0x00014CC4 File Offset: 0x00012EC4
	// (set) Token: 0x06000664 RID: 1636 RVA: 0x00014CA4 File Offset: 0x00012EA4
	public MothershipTitleData TitleData
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.DeleteMothershipTitleDataResponse_TitleData_get(this.swigCPtr);
			MothershipTitleData result = (intPtr == IntPtr.Zero) ? null : new MothershipTitleData(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteMothershipTitleDataResponse_TitleData_set(this.swigCPtr, MothershipTitleData.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000666 RID: 1638 RVA: 0x00014D01 File Offset: 0x00012F01
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.DeleteMothershipTitleDataResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000667 RID: 1639 RVA: 0x00014D1C File Offset: 0x00012F1C
	public static DeleteMothershipTitleDataResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.DeleteMothershipTitleDataResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		DeleteMothershipTitleDataResponse result = (intPtr == IntPtr.Zero) ? null : new DeleteMothershipTitleDataResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000668 RID: 1640 RVA: 0x00014D59 File Offset: 0x00012F59
	public DeleteMothershipTitleDataResponse() : this(MothershipApiPINVOKE.new_DeleteMothershipTitleDataResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400013D RID: 317
	private HandleRef swigCPtr;
}
