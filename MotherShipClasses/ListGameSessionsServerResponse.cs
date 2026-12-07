using System;
using System.Runtime.InteropServices;

// Token: 0x0200013C RID: 316
public class ListGameSessionsServerResponse : MothershipResponse
{
	// Token: 0x06000F1C RID: 3868 RVA: 0x0002F0EE File Offset: 0x0002D2EE
	internal ListGameSessionsServerResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListGameSessionsServerResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000F1D RID: 3869 RVA: 0x0002F10A File Offset: 0x0002D30A
	internal static HandleRef getCPtr(ListGameSessionsServerResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000F1E RID: 3870 RVA: 0x0002F121 File Offset: 0x0002D321
	internal static HandleRef swigRelease(ListGameSessionsServerResponse obj)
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

	// Token: 0x06000F1F RID: 3871 RVA: 0x0002F158 File Offset: 0x0002D358
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListGameSessionsServerResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000F20 RID: 3872 RVA: 0x0002F1D8 File Offset: 0x0002D3D8
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.ListGameSessionsServerResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000F21 RID: 3873 RVA: 0x0002F1F4 File Offset: 0x0002D3F4
	public static ListGameSessionsServerResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.ListGameSessionsServerResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		ListGameSessionsServerResponse result = (intPtr == IntPtr.Zero) ? null : new ListGameSessionsServerResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000223 RID: 547
	// (get) Token: 0x06000F23 RID: 3875 RVA: 0x0002F254 File Offset: 0x0002D454
	// (set) Token: 0x06000F22 RID: 3874 RVA: 0x0002F231 File Offset: 0x0002D431
	public GameSessionVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ListGameSessionsServerResponse_Results_get(this.swigCPtr);
			GameSessionVector result = (intPtr == IntPtr.Zero) ? null : new GameSessionVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListGameSessionsServerResponse_Results_set(this.swigCPtr, GameSessionVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000F24 RID: 3876 RVA: 0x0002F291 File Offset: 0x0002D491
	public ListGameSessionsServerResponse() : this(MothershipApiPINVOKE.new_ListGameSessionsServerResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040002DB RID: 731
	private HandleRef swigCPtr;
}
