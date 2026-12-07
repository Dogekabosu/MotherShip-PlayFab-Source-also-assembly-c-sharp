using System;
using System.Runtime.InteropServices;

// Token: 0x0200006A RID: 106
public class CreateSharedGroupResponse : MothershipResponse
{
	// Token: 0x06000557 RID: 1367 RVA: 0x000119EC File Offset: 0x0000FBEC
	internal CreateSharedGroupResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateSharedGroupResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000558 RID: 1368 RVA: 0x00011A08 File Offset: 0x0000FC08
	internal static HandleRef getCPtr(CreateSharedGroupResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000559 RID: 1369 RVA: 0x00011A1F File Offset: 0x0000FC1F
	internal static HandleRef swigRelease(CreateSharedGroupResponse obj)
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

	// Token: 0x0600055A RID: 1370 RVA: 0x00011A58 File Offset: 0x0000FC58
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateSharedGroupResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600055B RID: 1371 RVA: 0x00011AD8 File Offset: 0x0000FCD8
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.CreateSharedGroupResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600055C RID: 1372 RVA: 0x00011AF4 File Offset: 0x0000FCF4
	public static CreateSharedGroupResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.CreateSharedGroupResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		CreateSharedGroupResponse result = (intPtr == IntPtr.Zero) ? null : new CreateSharedGroupResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170000CF RID: 207
	// (get) Token: 0x0600055E RID: 1374 RVA: 0x00011B4C File Offset: 0x0000FD4C
	// (set) Token: 0x0600055D RID: 1373 RVA: 0x00011B31 File Offset: 0x0000FD31
	public string SharedGroupId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateSharedGroupResponse_SharedGroupId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateSharedGroupResponse_SharedGroupId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600055F RID: 1375 RVA: 0x00011B66 File Offset: 0x0000FD66
	public CreateSharedGroupResponse() : this(MothershipApiPINVOKE.new_CreateSharedGroupResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400010C RID: 268
	private HandleRef swigCPtr;
}
