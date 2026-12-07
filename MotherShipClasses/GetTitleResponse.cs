using System;
using System.Runtime.InteropServices;

// Token: 0x020000F3 RID: 243
public class GetTitleResponse : MothershipResponse
{
	// Token: 0x06000AE6 RID: 2790 RVA: 0x00023358 File Offset: 0x00021558
	internal GetTitleResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetTitleResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000AE7 RID: 2791 RVA: 0x00023374 File Offset: 0x00021574
	internal static HandleRef getCPtr(GetTitleResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000AE8 RID: 2792 RVA: 0x0002338B File Offset: 0x0002158B
	internal static HandleRef swigRelease(GetTitleResponse obj)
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

	// Token: 0x06000AE9 RID: 2793 RVA: 0x000233C4 File Offset: 0x000215C4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetTitleResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000AEA RID: 2794 RVA: 0x00023444 File Offset: 0x00021644
	public override bool ParseFromResponseString(string response)
	{
		bool titleResponse_ParseFromResponseString = MothershipApiPINVOKE.GetTitleResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return titleResponse_ParseFromResponseString;
	}

	// Token: 0x06000AEB RID: 2795 RVA: 0x00023460 File Offset: 0x00021660
	public static GetTitleResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr titleResponse_FromMothershipResponse = MothershipApiPINVOKE.GetTitleResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		GetTitleResponse result = (titleResponse_FromMothershipResponse == IntPtr.Zero) ? null : new GetTitleResponse(titleResponse_FromMothershipResponse, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000186 RID: 390
	// (get) Token: 0x06000AED RID: 2797 RVA: 0x000234B8 File Offset: 0x000216B8
	// (set) Token: 0x06000AEC RID: 2796 RVA: 0x0002349D File Offset: 0x0002169D
	public string title_id
	{
		get
		{
			string titleResponse_title_id_get = MothershipApiPINVOKE.GetTitleResponse_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return titleResponse_title_id_get;
		}
		set
		{
			MothershipApiPINVOKE.GetTitleResponse_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000187 RID: 391
	// (get) Token: 0x06000AEF RID: 2799 RVA: 0x000234ED File Offset: 0x000216ED
	// (set) Token: 0x06000AEE RID: 2798 RVA: 0x000234D2 File Offset: 0x000216D2
	public string title_name
	{
		get
		{
			string titleResponse_title_name_get = MothershipApiPINVOKE.GetTitleResponse_title_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return titleResponse_title_name_get;
		}
		set
		{
			MothershipApiPINVOKE.GetTitleResponse_title_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000AF0 RID: 2800 RVA: 0x00023507 File Offset: 0x00021707
	public GetTitleResponse() : this(MothershipApiPINVOKE.new_GetTitleResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000242 RID: 578
	private HandleRef swigCPtr;
}
