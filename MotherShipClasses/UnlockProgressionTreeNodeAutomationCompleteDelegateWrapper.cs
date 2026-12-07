using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200026F RID: 623
public class UnlockProgressionTreeNodeAutomationCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06003F0C RID: 16140 RVA: 0x00064036 File Offset: 0x00062236
	internal UnlockProgressionTreeNodeAutomationCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UnlockProgressionTreeNodeAutomationCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003F0D RID: 16141 RVA: 0x00064052 File Offset: 0x00062252
	internal static HandleRef getCPtr(UnlockProgressionTreeNodeAutomationCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003F0E RID: 16142 RVA: 0x00064069 File Offset: 0x00062269
	internal static HandleRef swigRelease(UnlockProgressionTreeNodeAutomationCompleteDelegateWrapper obj)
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

	// Token: 0x06003F0F RID: 16143 RVA: 0x000640A0 File Offset: 0x000622A0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UnlockProgressionTreeNodeAutomationCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003F10 RID: 16144 RVA: 0x00064120 File Offset: 0x00062320
	public UnlockProgressionTreeNodeAutomationCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_UnlockProgressionTreeNodeAutomationCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06003F11 RID: 16145 RVA: 0x00064141 File Offset: 0x00062341
	private void SwigDirectorConnect()
	{
		UnlockProgressionTreeNodeAutomationCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", UnlockProgressionTreeNodeAutomationCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new UnlockProgressionTreeNodeAutomationCompleteDelegateWrapper.SwigDelegateUnlockProgressionTreeNodeAutomationCompleteDelegateWrapper_0(UnlockProgressionTreeNodeAutomationCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.UnlockProgressionTreeNodeAutomationCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06003F12 RID: 16146 RVA: 0x00064180 File Offset: 0x00062380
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(UnlockProgressionTreeNodeAutomationCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06003F13 RID: 16147 RVA: 0x0006424D File Offset: 0x0006244D
	[MonoPInvokeCallback(typeof(UnlockProgressionTreeNodeAutomationCompleteDelegateWrapper.SwigDelegateUnlockProgressionTreeNodeAutomationCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		UnlockProgressionTreeNodeAutomationCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400056D RID: 1389
	private HandleRef swigCPtr;

	// Token: 0x0400056E RID: 1390
	protected static UnlockProgressionTreeNodeAutomationCompleteDelegateWrapper selfInstance;

	// Token: 0x0400056F RID: 1391
	private UnlockProgressionTreeNodeAutomationCompleteDelegateWrapper.SwigDelegateUnlockProgressionTreeNodeAutomationCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000570 RID: 1392
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003D5 RID: 981
	// (Invoke) Token: 0x060048D1 RID: 18641
	public delegate void SwigDelegateUnlockProgressionTreeNodeAutomationCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
