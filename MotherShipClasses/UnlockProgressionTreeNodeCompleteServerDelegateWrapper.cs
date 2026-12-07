using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000270 RID: 624
public class UnlockProgressionTreeNodeCompleteServerDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06003F15 RID: 16149 RVA: 0x000642B8 File Offset: 0x000624B8
	internal UnlockProgressionTreeNodeCompleteServerDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UnlockProgressionTreeNodeCompleteServerDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003F16 RID: 16150 RVA: 0x000642D4 File Offset: 0x000624D4
	internal static HandleRef getCPtr(UnlockProgressionTreeNodeCompleteServerDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003F17 RID: 16151 RVA: 0x000642EB File Offset: 0x000624EB
	internal static HandleRef swigRelease(UnlockProgressionTreeNodeCompleteServerDelegateWrapper obj)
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

	// Token: 0x06003F18 RID: 16152 RVA: 0x00064324 File Offset: 0x00062524
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UnlockProgressionTreeNodeCompleteServerDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003F19 RID: 16153 RVA: 0x000643A4 File Offset: 0x000625A4
	public UnlockProgressionTreeNodeCompleteServerDelegateWrapper() : this(MothershipApiPINVOKE.new_UnlockProgressionTreeNodeCompleteServerDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06003F1A RID: 16154 RVA: 0x000643C5 File Offset: 0x000625C5
	private void SwigDirectorConnect()
	{
		UnlockProgressionTreeNodeCompleteServerDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", UnlockProgressionTreeNodeCompleteServerDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new UnlockProgressionTreeNodeCompleteServerDelegateWrapper.SwigDelegateUnlockProgressionTreeNodeCompleteServerDelegateWrapper_0(UnlockProgressionTreeNodeCompleteServerDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.UnlockProgressionTreeNodeCompleteServerDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06003F1B RID: 16155 RVA: 0x00064404 File Offset: 0x00062604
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(UnlockProgressionTreeNodeCompleteServerDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06003F1C RID: 16156 RVA: 0x000644D1 File Offset: 0x000626D1
	[MonoPInvokeCallback(typeof(UnlockProgressionTreeNodeCompleteServerDelegateWrapper.SwigDelegateUnlockProgressionTreeNodeCompleteServerDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		UnlockProgressionTreeNodeCompleteServerDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000571 RID: 1393
	private HandleRef swigCPtr;

	// Token: 0x04000572 RID: 1394
	protected static UnlockProgressionTreeNodeCompleteServerDelegateWrapper selfInstance;

	// Token: 0x04000573 RID: 1395
	private UnlockProgressionTreeNodeCompleteServerDelegateWrapper.SwigDelegateUnlockProgressionTreeNodeCompleteServerDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000574 RID: 1396
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003D6 RID: 982
	// (Invoke) Token: 0x060048D5 RID: 18645
	public delegate void SwigDelegateUnlockProgressionTreeNodeCompleteServerDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
