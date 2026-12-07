using System;
using System.Runtime.InteropServices;

// Token: 0x0200028B RID: 651
public class UpdateGameSessionServerResponse : MothershipResponse
{
	// Token: 0x06004032 RID: 16434 RVA: 0x00067978 File Offset: 0x00065B78
	internal UpdateGameSessionServerResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateGameSessionServerResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06004033 RID: 16435 RVA: 0x00067994 File Offset: 0x00065B94
	internal static HandleRef getCPtr(UpdateGameSessionServerResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06004034 RID: 16436 RVA: 0x000679AB File Offset: 0x00065BAB
	internal static HandleRef swigRelease(UpdateGameSessionServerResponse obj)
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

	// Token: 0x06004035 RID: 16437 RVA: 0x000679E4 File Offset: 0x00065BE4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateGameSessionServerResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06004036 RID: 16438 RVA: 0x00067A64 File Offset: 0x00065C64
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.UpdateGameSessionServerResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06004037 RID: 16439 RVA: 0x00067A80 File Offset: 0x00065C80
	public static UpdateGameSessionServerResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.UpdateGameSessionServerResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		UpdateGameSessionServerResponse result = (intPtr == IntPtr.Zero) ? null : new UpdateGameSessionServerResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170005D9 RID: 1497
	// (get) Token: 0x06004039 RID: 16441 RVA: 0x00067AE0 File Offset: 0x00065CE0
	// (set) Token: 0x06004038 RID: 16440 RVA: 0x00067ABD File Offset: 0x00065CBD
	public GameSession Result
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.UpdateGameSessionServerResponse_Result_get(this.swigCPtr);
			GameSession result = (intPtr == IntPtr.Zero) ? null : new GameSession(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateGameSessionServerResponse_Result_set(this.swigCPtr, GameSession.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600403A RID: 16442 RVA: 0x00067B1D File Offset: 0x00065D1D
	public UpdateGameSessionServerResponse() : this(MothershipApiPINVOKE.new_UpdateGameSessionServerResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040005A4 RID: 1444
	private HandleRef swigCPtr;
}
