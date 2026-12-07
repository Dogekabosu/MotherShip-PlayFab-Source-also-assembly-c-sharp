using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020001E9 RID: 489
public class PlayerSteamBeginLoginResponseCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060036CB RID: 14027 RVA: 0x0004E538 File Offset: 0x0004C738
	internal PlayerSteamBeginLoginResponseCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.PlayerSteamBeginLoginResponseCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060036CC RID: 14028 RVA: 0x0004E554 File Offset: 0x0004C754
	internal static HandleRef getCPtr(PlayerSteamBeginLoginResponseCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060036CD RID: 14029 RVA: 0x0004E56B File Offset: 0x0004C76B
	internal static HandleRef swigRelease(PlayerSteamBeginLoginResponseCompleteDelegateWrapper obj)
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

	// Token: 0x060036CE RID: 14030 RVA: 0x0004E5A4 File Offset: 0x0004C7A4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_PlayerSteamBeginLoginResponseCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060036CF RID: 14031 RVA: 0x0004E624 File Offset: 0x0004C824
	public PlayerSteamBeginLoginResponseCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_PlayerSteamBeginLoginResponseCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060036D0 RID: 14032 RVA: 0x0004E645 File Offset: 0x0004C845
	private void SwigDirectorConnect()
	{
		PlayerSteamBeginLoginResponseCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", PlayerSteamBeginLoginResponseCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new PlayerSteamBeginLoginResponseCompleteDelegateWrapper.SwigDelegatePlayerSteamBeginLoginResponseCompleteDelegateWrapper_0(PlayerSteamBeginLoginResponseCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.PlayerSteamBeginLoginResponseCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060036D1 RID: 14033 RVA: 0x0004E684 File Offset: 0x0004C884
	private bool SwigDerivedClassHasMethod(string methodName, Type[] methodTypes)
	{
		foreach (MethodInfo methodInfo in base.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
		{
			if (!(methodInfo.DeclaringType == null) && !(methodInfo.Name != methodName))
			{
				ParameterInfo[] parameters = methodInfo.GetParameters();
				if (parameters.Length == methodTypes.Length)
				{
					bool flag = true;
					for (int j = 0; j < parameters.Length; j++)
					{
						if (parameters[j].ParameterType != methodTypes[j])
						{
							flag = false;
							break;
						}
					}
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(PlayerSteamBeginLoginResponseCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060036D2 RID: 14034 RVA: 0x0004E751 File Offset: 0x0004C951
	[MonoPInvokeCallback(typeof(PlayerSteamBeginLoginResponseCompleteDelegateWrapper.SwigDelegatePlayerSteamBeginLoginResponseCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		PlayerSteamBeginLoginResponseCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400046D RID: 1133
	private HandleRef swigCPtr;

	// Token: 0x0400046E RID: 1134
	protected static PlayerSteamBeginLoginResponseCompleteDelegateWrapper selfInstance;

	// Token: 0x0400046F RID: 1135
	private PlayerSteamBeginLoginResponseCompleteDelegateWrapper.SwigDelegatePlayerSteamBeginLoginResponseCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000470 RID: 1136
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003A4 RID: 932
	// (Invoke) Token: 0x060047E5 RID: 18405
	public delegate void SwigDelegatePlayerSteamBeginLoginResponseCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
