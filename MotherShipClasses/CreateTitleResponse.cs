using System;
using System.Runtime.InteropServices;

// Token: 0x0200006E RID: 110
public class CreateTitleResponse : MothershipResponse
{
	// Token: 0x0600057A RID: 1402 RVA: 0x000120DD File Offset: 0x000102DD
	internal CreateTitleResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateTitleResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600057B RID: 1403 RVA: 0x000120F9 File Offset: 0x000102F9
	internal static HandleRef getCPtr(CreateTitleResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600057C RID: 1404 RVA: 0x00012110 File Offset: 0x00010310
	internal static HandleRef swigRelease(CreateTitleResponse obj)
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

	// Token: 0x0600057D RID: 1405 RVA: 0x00012148 File Offset: 0x00010348
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateTitleResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600057E RID: 1406 RVA: 0x000121C8 File Offset: 0x000103C8
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.CreateTitleResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600057F RID: 1407 RVA: 0x000121E4 File Offset: 0x000103E4
	public static CreateTitleResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.CreateTitleResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		CreateTitleResponse result = (intPtr == IntPtr.Zero) ? null : new CreateTitleResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170000D2 RID: 210
	// (get) Token: 0x06000581 RID: 1409 RVA: 0x0001223C File Offset: 0x0001043C
	// (set) Token: 0x06000580 RID: 1408 RVA: 0x00012221 File Offset: 0x00010421
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateTitleResponse_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateTitleResponse_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000D3 RID: 211
	// (get) Token: 0x06000583 RID: 1411 RVA: 0x00012271 File Offset: 0x00010471
	// (set) Token: 0x06000582 RID: 1410 RVA: 0x00012256 File Offset: 0x00010456
	public string title_name
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateTitleResponse_title_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateTitleResponse_title_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000584 RID: 1412 RVA: 0x0001228B File Offset: 0x0001048B
	public CreateTitleResponse() : this(MothershipApiPINVOKE.new_CreateTitleResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000113 RID: 275
	private HandleRef swigCPtr;
}
