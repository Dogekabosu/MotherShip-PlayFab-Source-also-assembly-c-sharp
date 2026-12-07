using System;
using System.Runtime.InteropServices;

// Token: 0x02000141 RID: 321
public class ListMothershipTitleDataResponse : MothershipResponse
{
	// Token: 0x06000F4E RID: 3918 RVA: 0x0002FC5C File Offset: 0x0002DE5C
	internal ListMothershipTitleDataResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListMothershipTitleDataResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000F4F RID: 3919 RVA: 0x0002FC78 File Offset: 0x0002DE78
	internal static HandleRef getCPtr(ListMothershipTitleDataResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000F50 RID: 3920 RVA: 0x0002FC8F File Offset: 0x0002DE8F
	internal static HandleRef swigRelease(ListMothershipTitleDataResponse obj)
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

	// Token: 0x06000F51 RID: 3921 RVA: 0x0002FCC8 File Offset: 0x0002DEC8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListMothershipTitleDataResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x17000228 RID: 552
	// (get) Token: 0x06000F53 RID: 3923 RVA: 0x0002FD68 File Offset: 0x0002DF68
	// (set) Token: 0x06000F52 RID: 3922 RVA: 0x0002FD48 File Offset: 0x0002DF48
	public TitleDataVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ListMothershipTitleDataResponse_Results_get(this.swigCPtr);
			TitleDataVector result = (intPtr == IntPtr.Zero) ? null : new TitleDataVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListMothershipTitleDataResponse_Results_set(this.swigCPtr, TitleDataVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000F54 RID: 3924 RVA: 0x0002FDA5 File Offset: 0x0002DFA5
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.ListMothershipTitleDataResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000F55 RID: 3925 RVA: 0x0002FDC0 File Offset: 0x0002DFC0
	public static ListMothershipTitleDataResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.ListMothershipTitleDataResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		ListMothershipTitleDataResponse result = (intPtr == IntPtr.Zero) ? null : new ListMothershipTitleDataResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000F56 RID: 3926 RVA: 0x0002FDFD File Offset: 0x0002DFFD
	public ListMothershipTitleDataResponse() : this(MothershipApiPINVOKE.new_ListMothershipTitleDataResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040002E9 RID: 745
	private HandleRef swigCPtr;
}
