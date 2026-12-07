using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000248 RID: 584
public class StopMatchmakingCompleteServerDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06003BC8 RID: 15304 RVA: 0x0005C910 File Offset: 0x0005AB10
	internal StopMatchmakingCompleteServerDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.StopMatchmakingCompleteServerDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003BC9 RID: 15305 RVA: 0x0005C92C File Offset: 0x0005AB2C
	internal static HandleRef getCPtr(StopMatchmakingCompleteServerDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003BCA RID: 15306 RVA: 0x0005C943 File Offset: 0x0005AB43
	internal static HandleRef swigRelease(StopMatchmakingCompleteServerDelegateWrapper obj)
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

	// Token: 0x06003BCB RID: 15307 RVA: 0x0005C97C File Offset: 0x0005AB7C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_StopMatchmakingCompleteServerDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003BCC RID: 15308 RVA: 0x0005C9FC File Offset: 0x0005ABFC
	public StopMatchmakingCompleteServerDelegateWrapper() : this(MothershipApiPINVOKE.new_StopMatchmakingCompleteServerDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06003BCD RID: 15309 RVA: 0x0005CA1D File Offset: 0x0005AC1D
	private void SwigDirectorConnect()
	{
		StopMatchmakingCompleteServerDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", StopMatchmakingCompleteServerDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new StopMatchmakingCompleteServerDelegateWrapper.SwigDelegateStopMatchmakingCompleteServerDelegateWrapper_0(StopMatchmakingCompleteServerDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.StopMatchmakingCompleteServerDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06003BCE RID: 15310 RVA: 0x0005CA5C File Offset: 0x0005AC5C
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(StopMatchmakingCompleteServerDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06003BCF RID: 15311 RVA: 0x0005CB29 File Offset: 0x0005AD29
	[MonoPInvokeCallback(typeof(StopMatchmakingCompleteServerDelegateWrapper.SwigDelegateStopMatchmakingCompleteServerDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		StopMatchmakingCompleteServerDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000531 RID: 1329
	private HandleRef swigCPtr;

	// Token: 0x04000532 RID: 1330
	protected static StopMatchmakingCompleteServerDelegateWrapper selfInstance;

	// Token: 0x04000533 RID: 1331
	private StopMatchmakingCompleteServerDelegateWrapper.SwigDelegateStopMatchmakingCompleteServerDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000534 RID: 1332
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003C7 RID: 967
	// (Invoke) Token: 0x0600487F RID: 18559
	public delegate void SwigDelegateStopMatchmakingCompleteServerDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
