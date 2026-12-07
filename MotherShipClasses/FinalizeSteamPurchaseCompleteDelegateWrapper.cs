using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020000AD RID: 173
public class FinalizeSteamPurchaseCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x0600080D RID: 2061 RVA: 0x0001A1B0 File Offset: 0x000183B0
	internal FinalizeSteamPurchaseCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.FinalizeSteamPurchaseCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600080E RID: 2062 RVA: 0x0001A1CC File Offset: 0x000183CC
	internal static HandleRef getCPtr(FinalizeSteamPurchaseCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600080F RID: 2063 RVA: 0x0001A1E3 File Offset: 0x000183E3
	internal static HandleRef swigRelease(FinalizeSteamPurchaseCompleteDelegateWrapper obj)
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

	// Token: 0x06000810 RID: 2064 RVA: 0x0001A21C File Offset: 0x0001841C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_FinalizeSteamPurchaseCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000811 RID: 2065 RVA: 0x0001A29C File Offset: 0x0001849C
	public FinalizeSteamPurchaseCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_FinalizeSteamPurchaseCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000812 RID: 2066 RVA: 0x0001A2BD File Offset: 0x000184BD
	private void SwigDirectorConnect()
	{
		FinalizeSteamPurchaseCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", FinalizeSteamPurchaseCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new FinalizeSteamPurchaseCompleteDelegateWrapper.SwigDelegateFinalizeSteamPurchaseCompleteDelegateWrapper_0(FinalizeSteamPurchaseCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.FinalizeSteamPurchaseCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000813 RID: 2067 RVA: 0x0001A2FC File Offset: 0x000184FC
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(FinalizeSteamPurchaseCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000814 RID: 2068 RVA: 0x0001A3C9 File Offset: 0x000185C9
	[MonoPInvokeCallback(typeof(FinalizeSteamPurchaseCompleteDelegateWrapper.SwigDelegateFinalizeSteamPurchaseCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		FinalizeSteamPurchaseCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000198 RID: 408
	private HandleRef swigCPtr;

	// Token: 0x04000199 RID: 409
	protected static FinalizeSteamPurchaseCompleteDelegateWrapper selfInstance;

	// Token: 0x0400019A RID: 410
	private FinalizeSteamPurchaseCompleteDelegateWrapper.SwigDelegateFinalizeSteamPurchaseCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400019B RID: 411
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000338 RID: 824
	// (Invoke) Token: 0x060045E0 RID: 17888
	public delegate void SwigDelegateFinalizeSteamPurchaseCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
