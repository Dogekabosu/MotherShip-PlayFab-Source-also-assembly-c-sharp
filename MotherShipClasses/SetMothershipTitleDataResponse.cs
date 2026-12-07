using System;
using System.Runtime.InteropServices;

// Token: 0x0200022C RID: 556
public class SetMothershipTitleDataResponse : MothershipResponse
{
	// Token: 0x06003A7A RID: 14970 RVA: 0x00058C95 File Offset: 0x00056E95
	internal SetMothershipTitleDataResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.SetMothershipTitleDataResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003A7B RID: 14971 RVA: 0x00058CB1 File Offset: 0x00056EB1
	internal static HandleRef getCPtr(SetMothershipTitleDataResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003A7C RID: 14972 RVA: 0x00058CC8 File Offset: 0x00056EC8
	internal static HandleRef swigRelease(SetMothershipTitleDataResponse obj)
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

	// Token: 0x06003A7D RID: 14973 RVA: 0x00058D00 File Offset: 0x00056F00
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_SetMothershipTitleDataResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x170004F1 RID: 1265
	// (get) Token: 0x06003A7F RID: 14975 RVA: 0x00058DA0 File Offset: 0x00056FA0
	// (set) Token: 0x06003A7E RID: 14974 RVA: 0x00058D80 File Offset: 0x00056F80
	public MothershipTitleData TitleData
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.SetMothershipTitleDataResponse_TitleData_get(this.swigCPtr);
			MothershipTitleData result = (intPtr == IntPtr.Zero) ? null : new MothershipTitleData(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SetMothershipTitleDataResponse_TitleData_set(this.swigCPtr, MothershipTitleData.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003A80 RID: 14976 RVA: 0x00058DDD File Offset: 0x00056FDD
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.SetMothershipTitleDataResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003A81 RID: 14977 RVA: 0x00058DF8 File Offset: 0x00056FF8
	public static SetMothershipTitleDataResponse FromMothershipResponse(MothershipResponse respnose)
	{
		IntPtr intPtr = MothershipApiPINVOKE.SetMothershipTitleDataResponse_FromMothershipResponse(MothershipResponse.getCPtr(respnose));
		SetMothershipTitleDataResponse result = (intPtr == IntPtr.Zero) ? null : new SetMothershipTitleDataResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003A82 RID: 14978 RVA: 0x00058E35 File Offset: 0x00057035
	public SetMothershipTitleDataResponse() : this(MothershipApiPINVOKE.new_SetMothershipTitleDataResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040004FB RID: 1275
	private HandleRef swigCPtr;
}
