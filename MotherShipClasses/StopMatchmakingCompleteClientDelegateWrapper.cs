using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000247 RID: 583
public class StopMatchmakingCompleteClientDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06003BBF RID: 15295 RVA: 0x0005C68C File Offset: 0x0005A88C
	internal StopMatchmakingCompleteClientDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.StopMatchmakingCompleteClientDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003BC0 RID: 15296 RVA: 0x0005C6A8 File Offset: 0x0005A8A8
	internal static HandleRef getCPtr(StopMatchmakingCompleteClientDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003BC1 RID: 15297 RVA: 0x0005C6BF File Offset: 0x0005A8BF
	internal static HandleRef swigRelease(StopMatchmakingCompleteClientDelegateWrapper obj)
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

	// Token: 0x06003BC2 RID: 15298 RVA: 0x0005C6F8 File Offset: 0x0005A8F8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_StopMatchmakingCompleteClientDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003BC3 RID: 15299 RVA: 0x0005C778 File Offset: 0x0005A978
	public StopMatchmakingCompleteClientDelegateWrapper() : this(MothershipApiPINVOKE.new_StopMatchmakingCompleteClientDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06003BC4 RID: 15300 RVA: 0x0005C799 File Offset: 0x0005A999
	private void SwigDirectorConnect()
	{
		StopMatchmakingCompleteClientDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", StopMatchmakingCompleteClientDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new StopMatchmakingCompleteClientDelegateWrapper.SwigDelegateStopMatchmakingCompleteClientDelegateWrapper_0(StopMatchmakingCompleteClientDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.StopMatchmakingCompleteClientDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06003BC5 RID: 15301 RVA: 0x0005C7D8 File Offset: 0x0005A9D8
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(StopMatchmakingCompleteClientDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06003BC6 RID: 15302 RVA: 0x0005C8A5 File Offset: 0x0005AAA5
	[MonoPInvokeCallback(typeof(StopMatchmakingCompleteClientDelegateWrapper.SwigDelegateStopMatchmakingCompleteClientDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		StopMatchmakingCompleteClientDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400052D RID: 1325
	private HandleRef swigCPtr;

	// Token: 0x0400052E RID: 1326
	protected static StopMatchmakingCompleteClientDelegateWrapper selfInstance;

	// Token: 0x0400052F RID: 1327
	private StopMatchmakingCompleteClientDelegateWrapper.SwigDelegateStopMatchmakingCompleteClientDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000530 RID: 1328
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003C6 RID: 966
	// (Invoke) Token: 0x0600487B RID: 18555
	public delegate void SwigDelegateStopMatchmakingCompleteClientDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
