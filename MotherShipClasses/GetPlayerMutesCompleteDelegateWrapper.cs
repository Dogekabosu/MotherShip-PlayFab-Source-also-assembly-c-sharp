using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020000D4 RID: 212
public class GetPlayerMutesCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060009B0 RID: 2480 RVA: 0x0001F2F8 File Offset: 0x0001D4F8
	internal GetPlayerMutesCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetPlayerMutesCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060009B1 RID: 2481 RVA: 0x0001F314 File Offset: 0x0001D514
	internal static HandleRef getCPtr(GetPlayerMutesCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060009B2 RID: 2482 RVA: 0x0001F32B File Offset: 0x0001D52B
	internal static HandleRef swigRelease(GetPlayerMutesCompleteDelegateWrapper obj)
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

	// Token: 0x060009B3 RID: 2483 RVA: 0x0001F364 File Offset: 0x0001D564
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetPlayerMutesCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060009B4 RID: 2484 RVA: 0x0001F3E4 File Offset: 0x0001D5E4
	public GetPlayerMutesCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_GetPlayerMutesCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060009B5 RID: 2485 RVA: 0x0001F405 File Offset: 0x0001D605
	private void SwigDirectorConnect()
	{
		GetPlayerMutesCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", GetPlayerMutesCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new GetPlayerMutesCompleteDelegateWrapper.SwigDelegateGetPlayerMutesCompleteDelegateWrapper_0(GetPlayerMutesCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.GetPlayerMutesCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060009B6 RID: 2486 RVA: 0x0001F444 File Offset: 0x0001D644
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(GetPlayerMutesCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060009B7 RID: 2487 RVA: 0x0001F511 File Offset: 0x0001D711
	[MonoPInvokeCallback(typeof(GetPlayerMutesCompleteDelegateWrapper.SwigDelegateGetPlayerMutesCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		GetPlayerMutesCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040001F7 RID: 503
	private HandleRef swigCPtr;

	// Token: 0x040001F8 RID: 504
	protected static GetPlayerMutesCompleteDelegateWrapper selfInstance;

	// Token: 0x040001F9 RID: 505
	private GetPlayerMutesCompleteDelegateWrapper.SwigDelegateGetPlayerMutesCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040001FA RID: 506
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000345 RID: 837
	// (Invoke) Token: 0x06004616 RID: 17942
	public delegate void SwigDelegateGetPlayerMutesCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
