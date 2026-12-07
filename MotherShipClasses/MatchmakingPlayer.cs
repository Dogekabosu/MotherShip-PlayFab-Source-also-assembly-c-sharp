using System;
using System.Runtime.InteropServices;

// Token: 0x0200017E RID: 382
public class MatchmakingPlayer : IDisposable
{
	// Token: 0x0600121B RID: 4635 RVA: 0x000381FC File Offset: 0x000363FC
	internal MatchmakingPlayer(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600121C RID: 4636 RVA: 0x00038218 File Offset: 0x00036418
	internal static HandleRef getCPtr(MatchmakingPlayer obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600121D RID: 4637 RVA: 0x0003822F File Offset: 0x0003642F
	internal static HandleRef swigRelease(MatchmakingPlayer obj)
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

	// Token: 0x0600121E RID: 4638 RVA: 0x00038268 File Offset: 0x00036468
	~MatchmakingPlayer()
	{
		this.Dispose(false);
	}

	// Token: 0x0600121F RID: 4639 RVA: 0x00038298 File Offset: 0x00036498
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06001220 RID: 4640 RVA: 0x000382A8 File Offset: 0x000364A8
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MatchmakingPlayer(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x1700028A RID: 650
	// (get) Token: 0x06001222 RID: 4642 RVA: 0x0003833B File Offset: 0x0003653B
	// (set) Token: 0x06001221 RID: 4641 RVA: 0x00038320 File Offset: 0x00036520
	public string player_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MatchmakingPlayer_player_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MatchmakingPlayer_player_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700028B RID: 651
	// (get) Token: 0x06001224 RID: 4644 RVA: 0x00038378 File Offset: 0x00036578
	// (set) Token: 0x06001223 RID: 4643 RVA: 0x00038355 File Offset: 0x00036555
	public StringKeyValueMap attributes
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MatchmakingPlayer_attributes_get(this.swigCPtr);
			StringKeyValueMap result = (intPtr == IntPtr.Zero) ? null : new StringKeyValueMap(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MatchmakingPlayer_attributes_set(this.swigCPtr, StringKeyValueMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700028C RID: 652
	// (get) Token: 0x06001226 RID: 4646 RVA: 0x000383D8 File Offset: 0x000365D8
	// (set) Token: 0x06001225 RID: 4645 RVA: 0x000383B5 File Offset: 0x000365B5
	public StringIntMap latency_in_ms
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MatchmakingPlayer_latency_in_ms_get(this.swigCPtr);
			StringIntMap result = (intPtr == IntPtr.Zero) ? null : new StringIntMap(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MatchmakingPlayer_latency_in_ms_set(this.swigCPtr, StringIntMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700028D RID: 653
	// (get) Token: 0x06001228 RID: 4648 RVA: 0x00038430 File Offset: 0x00036630
	// (set) Token: 0x06001227 RID: 4647 RVA: 0x00038415 File Offset: 0x00036615
	public string team
	{
		get
		{
			string result = MothershipApiPINVOKE.MatchmakingPlayer_team_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MatchmakingPlayer_team_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06001229 RID: 4649 RVA: 0x0003844A File Offset: 0x0003664A
	public MatchmakingPlayer() : this(MothershipApiPINVOKE.new_MatchmakingPlayer(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000368 RID: 872
	private HandleRef swigCPtr;

	// Token: 0x04000369 RID: 873
	protected bool swigCMemOwn;
}
