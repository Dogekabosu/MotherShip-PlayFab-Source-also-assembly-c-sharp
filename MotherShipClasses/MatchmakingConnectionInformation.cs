using System;
using System.Runtime.InteropServices;

// Token: 0x0200017D RID: 381
public class MatchmakingConnectionInformation : GameSessionConnectionInformation
{
	// Token: 0x06001212 RID: 4626 RVA: 0x0003806B File Offset: 0x0003626B
	internal MatchmakingConnectionInformation(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.MatchmakingConnectionInformation_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06001213 RID: 4627 RVA: 0x00038087 File Offset: 0x00036287
	internal static HandleRef getCPtr(MatchmakingConnectionInformation obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06001214 RID: 4628 RVA: 0x0003809E File Offset: 0x0003629E
	internal static HandleRef swigRelease(MatchmakingConnectionInformation obj)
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

	// Token: 0x06001215 RID: 4629 RVA: 0x000380D8 File Offset: 0x000362D8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MatchmakingConnectionInformation(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x17000289 RID: 649
	// (get) Token: 0x06001217 RID: 4631 RVA: 0x00038178 File Offset: 0x00036378
	// (set) Token: 0x06001216 RID: 4630 RVA: 0x00038158 File Offset: 0x00036358
	public MatchedPlayerSessionMap matched_player_sessions
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MatchmakingConnectionInformation_matched_player_sessions_get(this.swigCPtr);
			MatchedPlayerSessionMap result = (intPtr == IntPtr.Zero) ? null : new MatchedPlayerSessionMap(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MatchmakingConnectionInformation_matched_player_sessions_set(this.swigCPtr, MatchedPlayerSessionMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06001218 RID: 4632 RVA: 0x000381B5 File Offset: 0x000363B5
	public bool ParseFromJson(SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t object_)
	{
		bool result = MothershipApiPINVOKE.MatchmakingConnectionInformation_ParseFromJson(this.swigCPtr, SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t.getCPtr(object_));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06001219 RID: 4633 RVA: 0x000381D5 File Offset: 0x000363D5
	public MatchmakingConnectionInformation() : this(MothershipApiPINVOKE.new_MatchmakingConnectionInformation(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000366 RID: 870
	private HandleRef swigCPtr;

	// Token: 0x04000367 RID: 871
	public static readonly string matched_player_sessions_name = MothershipApiPINVOKE.MatchmakingConnectionInformation_matched_player_sessions_name_get();
}
