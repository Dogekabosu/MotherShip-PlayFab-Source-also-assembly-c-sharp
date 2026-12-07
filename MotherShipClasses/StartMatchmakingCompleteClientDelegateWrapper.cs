using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000243 RID: 579
public class StartMatchmakingCompleteClientDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06003BA0 RID: 15264 RVA: 0x0005C004 File Offset: 0x0005A204
	internal StartMatchmakingCompleteClientDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.StartMatchmakingCompleteClientDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003BA1 RID: 15265 RVA: 0x0005C020 File Offset: 0x0005A220
	internal static HandleRef getCPtr(StartMatchmakingCompleteClientDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003BA2 RID: 15266 RVA: 0x0005C037 File Offset: 0x0005A237
	internal static HandleRef swigRelease(StartMatchmakingCompleteClientDelegateWrapper obj)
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

	// Token: 0x06003BA3 RID: 15267 RVA: 0x0005C070 File Offset: 0x0005A270
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_StartMatchmakingCompleteClientDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003BA4 RID: 15268 RVA: 0x0005C0F0 File Offset: 0x0005A2F0
	public StartMatchmakingCompleteClientDelegateWrapper() : this(MothershipApiPINVOKE.new_StartMatchmakingCompleteClientDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06003BA5 RID: 15269 RVA: 0x0005C111 File Offset: 0x0005A311
	private void SwigDirectorConnect()
	{
		StartMatchmakingCompleteClientDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", StartMatchmakingCompleteClientDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new StartMatchmakingCompleteClientDelegateWrapper.SwigDelegateStartMatchmakingCompleteClientDelegateWrapper_0(StartMatchmakingCompleteClientDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.StartMatchmakingCompleteClientDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06003BA6 RID: 15270 RVA: 0x0005C150 File Offset: 0x0005A350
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(StartMatchmakingCompleteClientDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06003BA7 RID: 15271 RVA: 0x0005C21D File Offset: 0x0005A41D
	[MonoPInvokeCallback(typeof(StartMatchmakingCompleteClientDelegateWrapper.SwigDelegateStartMatchmakingCompleteClientDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		StartMatchmakingCompleteClientDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000526 RID: 1318
	private HandleRef swigCPtr;

	// Token: 0x04000527 RID: 1319
	protected static StartMatchmakingCompleteClientDelegateWrapper selfInstance;

	// Token: 0x04000528 RID: 1320
	private StartMatchmakingCompleteClientDelegateWrapper.SwigDelegateStartMatchmakingCompleteClientDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000529 RID: 1321
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003C5 RID: 965
	// (Invoke) Token: 0x06004877 RID: 18551
	public delegate void SwigDelegateStartMatchmakingCompleteClientDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
