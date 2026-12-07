using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000274 RID: 628
public class UnregisterGameSessionCompleteAutomationDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06003F45 RID: 16197 RVA: 0x00064B24 File Offset: 0x00062D24
	internal UnregisterGameSessionCompleteAutomationDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UnregisterGameSessionCompleteAutomationDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003F46 RID: 16198 RVA: 0x00064B40 File Offset: 0x00062D40
	internal static HandleRef getCPtr(UnregisterGameSessionCompleteAutomationDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003F47 RID: 16199 RVA: 0x00064B57 File Offset: 0x00062D57
	internal static HandleRef swigRelease(UnregisterGameSessionCompleteAutomationDelegateWrapper obj)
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

	// Token: 0x06003F48 RID: 16200 RVA: 0x00064B90 File Offset: 0x00062D90
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UnregisterGameSessionCompleteAutomationDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003F49 RID: 16201 RVA: 0x00064C10 File Offset: 0x00062E10
	public UnregisterGameSessionCompleteAutomationDelegateWrapper() : this(MothershipApiPINVOKE.new_UnregisterGameSessionCompleteAutomationDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06003F4A RID: 16202 RVA: 0x00064C31 File Offset: 0x00062E31
	private void SwigDirectorConnect()
	{
		UnregisterGameSessionCompleteAutomationDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", UnregisterGameSessionCompleteAutomationDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new UnregisterGameSessionCompleteAutomationDelegateWrapper.SwigDelegateUnregisterGameSessionCompleteAutomationDelegateWrapper_0(UnregisterGameSessionCompleteAutomationDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.UnregisterGameSessionCompleteAutomationDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06003F4B RID: 16203 RVA: 0x00064C70 File Offset: 0x00062E70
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(UnregisterGameSessionCompleteAutomationDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06003F4C RID: 16204 RVA: 0x00064D3D File Offset: 0x00062F3D
	[MonoPInvokeCallback(typeof(UnregisterGameSessionCompleteAutomationDelegateWrapper.SwigDelegateUnregisterGameSessionCompleteAutomationDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		UnregisterGameSessionCompleteAutomationDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000578 RID: 1400
	private HandleRef swigCPtr;

	// Token: 0x04000579 RID: 1401
	protected static UnregisterGameSessionCompleteAutomationDelegateWrapper selfInstance;

	// Token: 0x0400057A RID: 1402
	private UnregisterGameSessionCompleteAutomationDelegateWrapper.SwigDelegateUnregisterGameSessionCompleteAutomationDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400057B RID: 1403
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003D7 RID: 983
	// (Invoke) Token: 0x060048D9 RID: 18649
	public delegate void SwigDelegateUnregisterGameSessionCompleteAutomationDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
