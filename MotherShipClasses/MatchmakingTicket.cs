using System;
using System.Runtime.InteropServices;

// Token: 0x02000180 RID: 384
public class MatchmakingTicket : IDisposable
{
	// Token: 0x0600125C RID: 4700 RVA: 0x00038BCB File Offset: 0x00036DCB
	internal MatchmakingTicket(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600125D RID: 4701 RVA: 0x00038BE7 File Offset: 0x00036DE7
	internal static HandleRef getCPtr(MatchmakingTicket obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600125E RID: 4702 RVA: 0x00038BFE File Offset: 0x00036DFE
	internal static HandleRef swigRelease(MatchmakingTicket obj)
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

	// Token: 0x0600125F RID: 4703 RVA: 0x00038C38 File Offset: 0x00036E38
	~MatchmakingTicket()
	{
		this.Dispose(false);
	}

	// Token: 0x06001260 RID: 4704 RVA: 0x00038C68 File Offset: 0x00036E68
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06001261 RID: 4705 RVA: 0x00038C78 File Offset: 0x00036E78
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MatchmakingTicket(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x17000295 RID: 661
	// (get) Token: 0x06001263 RID: 4707 RVA: 0x00038D0B File Offset: 0x00036F0B
	// (set) Token: 0x06001262 RID: 4706 RVA: 0x00038CF0 File Offset: 0x00036EF0
	public string ticket_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MatchmakingTicket_ticket_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MatchmakingTicket_ticket_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000296 RID: 662
	// (get) Token: 0x06001265 RID: 4709 RVA: 0x00038D40 File Offset: 0x00036F40
	// (set) Token: 0x06001264 RID: 4708 RVA: 0x00038D25 File Offset: 0x00036F25
	public string status
	{
		get
		{
			string result = MothershipApiPINVOKE.MatchmakingTicket_status_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MatchmakingTicket_status_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000297 RID: 663
	// (get) Token: 0x06001267 RID: 4711 RVA: 0x00038D75 File Offset: 0x00036F75
	// (set) Token: 0x06001266 RID: 4710 RVA: 0x00038D5A File Offset: 0x00036F5A
	public string start_time
	{
		get
		{
			string result = MothershipApiPINVOKE.MatchmakingTicket_start_time_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MatchmakingTicket_start_time_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000298 RID: 664
	// (get) Token: 0x06001269 RID: 4713 RVA: 0x00038DAA File Offset: 0x00036FAA
	// (set) Token: 0x06001268 RID: 4712 RVA: 0x00038D8F File Offset: 0x00036F8F
	public int estimated_wait_time
	{
		get
		{
			int result = MothershipApiPINVOKE.MatchmakingTicket_estimated_wait_time_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MatchmakingTicket_estimated_wait_time_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000299 RID: 665
	// (get) Token: 0x0600126B RID: 4715 RVA: 0x00038DE4 File Offset: 0x00036FE4
	// (set) Token: 0x0600126A RID: 4714 RVA: 0x00038DC4 File Offset: 0x00036FC4
	public MatchmakingConnectionInformation connection_information
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MatchmakingTicket_connection_information_get(this.swigCPtr);
			MatchmakingConnectionInformation result = (intPtr == IntPtr.Zero) ? null : new MatchmakingConnectionInformation(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MatchmakingTicket_connection_information_set(this.swigCPtr, MatchmakingConnectionInformation.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700029A RID: 666
	// (get) Token: 0x0600126D RID: 4717 RVA: 0x00038E44 File Offset: 0x00037044
	// (set) Token: 0x0600126C RID: 4716 RVA: 0x00038E21 File Offset: 0x00037021
	public MatchmakingTicketPlayerMap players
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MatchmakingTicket_players_get(this.swigCPtr);
			MatchmakingTicketPlayerMap result = (intPtr == IntPtr.Zero) ? null : new MatchmakingTicketPlayerMap(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MatchmakingTicket_players_set(this.swigCPtr, MatchmakingTicketPlayerMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600126E RID: 4718 RVA: 0x00038E81 File Offset: 0x00037081
	public bool ParseFromJson(SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t object_)
	{
		bool result = MothershipApiPINVOKE.MatchmakingTicket_ParseFromJson(this.swigCPtr, SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t.getCPtr(object_));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600126F RID: 4719 RVA: 0x00038EA1 File Offset: 0x000370A1
	public MatchmakingTicket() : this(MothershipApiPINVOKE.new_MatchmakingTicket(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400036C RID: 876
	private HandleRef swigCPtr;

	// Token: 0x0400036D RID: 877
	protected bool swigCMemOwn;

	// Token: 0x0400036E RID: 878
	public static readonly string ticket_id_name = MothershipApiPINVOKE.MatchmakingTicket_ticket_id_name_get();

	// Token: 0x0400036F RID: 879
	public static readonly string status_name = MothershipApiPINVOKE.MatchmakingTicket_status_name_get();

	// Token: 0x04000370 RID: 880
	public static readonly string start_time_name = MothershipApiPINVOKE.MatchmakingTicket_start_time_name_get();

	// Token: 0x04000371 RID: 881
	public static readonly string estimated_wait_time_name = MothershipApiPINVOKE.MatchmakingTicket_estimated_wait_time_name_get();

	// Token: 0x04000372 RID: 882
	public static readonly string connection_information_name = MothershipApiPINVOKE.MatchmakingTicket_connection_information_name_get();

	// Token: 0x04000373 RID: 883
	public static readonly string players_name = MothershipApiPINVOKE.MatchmakingTicket_players_name_get();
}
