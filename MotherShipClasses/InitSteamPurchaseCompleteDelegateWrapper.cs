using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200010D RID: 269
public class InitSteamPurchaseCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000C57 RID: 3159 RVA: 0x00027764 File Offset: 0x00025964
	internal InitSteamPurchaseCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.InitSteamPurchaseCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000C58 RID: 3160 RVA: 0x00027780 File Offset: 0x00025980
	internal static HandleRef getCPtr(InitSteamPurchaseCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000C59 RID: 3161 RVA: 0x00027797 File Offset: 0x00025997
	internal static HandleRef swigRelease(InitSteamPurchaseCompleteDelegateWrapper obj)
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

	// Token: 0x06000C5A RID: 3162 RVA: 0x000277D0 File Offset: 0x000259D0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_InitSteamPurchaseCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000C5B RID: 3163 RVA: 0x00027850 File Offset: 0x00025A50
	public InitSteamPurchaseCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_InitSteamPurchaseCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000C5C RID: 3164 RVA: 0x00027871 File Offset: 0x00025A71
	private void SwigDirectorConnect()
	{
		InitSteamPurchaseCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", InitSteamPurchaseCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new InitSteamPurchaseCompleteDelegateWrapper.SwigDelegateInitSteamPurchaseCompleteDelegateWrapper_0(InitSteamPurchaseCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.InitSteamPurchaseCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000C5D RID: 3165 RVA: 0x000278B0 File Offset: 0x00025AB0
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(InitSteamPurchaseCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000C5E RID: 3166 RVA: 0x0002797D File Offset: 0x00025B7D
	[MonoPInvokeCallback(typeof(InitSteamPurchaseCompleteDelegateWrapper.SwigDelegateInitSteamPurchaseCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		InitSteamPurchaseCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400027B RID: 635
	private HandleRef swigCPtr;

	// Token: 0x0400027C RID: 636
	protected static InitSteamPurchaseCompleteDelegateWrapper selfInstance;

	// Token: 0x0400027D RID: 637
	private InitSteamPurchaseCompleteDelegateWrapper.SwigDelegateInitSteamPurchaseCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400027E RID: 638
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200035E RID: 862
	// (Invoke) Token: 0x06004680 RID: 18048
	public delegate void SwigDelegateInitSteamPurchaseCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
