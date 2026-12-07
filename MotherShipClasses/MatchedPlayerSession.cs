using System;
using System.Runtime.InteropServices;

// Token: 0x0200017B RID: 379
public class MatchedPlayerSession : IDisposable
{
	// Token: 0x060011E4 RID: 4580 RVA: 0x000379D0 File Offset: 0x00035BD0
	internal MatchedPlayerSession(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060011E5 RID: 4581 RVA: 0x000379EC File Offset: 0x00035BEC
	internal static HandleRef getCPtr(MatchedPlayerSession obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060011E6 RID: 4582 RVA: 0x00037A03 File Offset: 0x00035C03
	internal static HandleRef swigRelease(MatchedPlayerSession obj)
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

	// Token: 0x060011E7 RID: 4583 RVA: 0x00037A3C File Offset: 0x00035C3C
	~MatchedPlayerSession()
	{
		this.Dispose(false);
	}

	// Token: 0x060011E8 RID: 4584 RVA: 0x00037A6C File Offset: 0x00035C6C
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060011E9 RID: 4585 RVA: 0x00037A7C File Offset: 0x00035C7C
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MatchedPlayerSession(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x17000282 RID: 642
	// (get) Token: 0x060011EB RID: 4587 RVA: 0x00037B0F File Offset: 0x00035D0F
	// (set) Token: 0x060011EA RID: 4586 RVA: 0x00037AF4 File Offset: 0x00035CF4
	public string player_session_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MatchedPlayerSession_player_session_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MatchedPlayerSession_player_session_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000283 RID: 643
	// (get) Token: 0x060011ED RID: 4589 RVA: 0x00037B44 File Offset: 0x00035D44
	// (set) Token: 0x060011EC RID: 4588 RVA: 0x00037B29 File Offset: 0x00035D29
	public string team
	{
		get
		{
			string result = MothershipApiPINVOKE.MatchedPlayerSession_team_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MatchedPlayerSession_team_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060011EE RID: 4590 RVA: 0x00037B5E File Offset: 0x00035D5E
	public MatchedPlayerSession() : this(MothershipApiPINVOKE.new_MatchedPlayerSession(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000360 RID: 864
	private HandleRef swigCPtr;

	// Token: 0x04000361 RID: 865
	protected bool swigCMemOwn;

	// Token: 0x04000362 RID: 866
	public static readonly string player_session_id_name = MothershipApiPINVOKE.MatchedPlayerSession_player_session_id_name_get();

	// Token: 0x04000363 RID: 867
	public static readonly string team_name = MothershipApiPINVOKE.MatchedPlayerSession_team_name_get();
}
