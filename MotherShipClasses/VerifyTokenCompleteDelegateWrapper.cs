using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020002CB RID: 715
public class VerifyTokenCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060043FC RID: 17404 RVA: 0x00072328 File Offset: 0x00070528
	internal VerifyTokenCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.VerifyTokenCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060043FD RID: 17405 RVA: 0x00072344 File Offset: 0x00070544
	internal static HandleRef getCPtr(VerifyTokenCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060043FE RID: 17406 RVA: 0x0007235B File Offset: 0x0007055B
	internal static HandleRef swigRelease(VerifyTokenCompleteDelegateWrapper obj)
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

	// Token: 0x060043FF RID: 17407 RVA: 0x00072394 File Offset: 0x00070594
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_VerifyTokenCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06004400 RID: 17408 RVA: 0x00072414 File Offset: 0x00070614
	public VerifyTokenCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_VerifyTokenCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06004401 RID: 17409 RVA: 0x00072435 File Offset: 0x00070635
	private void SwigDirectorConnect()
	{
		VerifyTokenCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", VerifyTokenCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new VerifyTokenCompleteDelegateWrapper.SwigDelegateVerifyTokenCompleteDelegateWrapper_0(VerifyTokenCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.VerifyTokenCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06004402 RID: 17410 RVA: 0x00072474 File Offset: 0x00070674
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(VerifyTokenCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06004403 RID: 17411 RVA: 0x00072541 File Offset: 0x00070741
	[MonoPInvokeCallback(typeof(VerifyTokenCompleteDelegateWrapper.SwigDelegateVerifyTokenCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		VerifyTokenCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000621 RID: 1569
	private HandleRef swigCPtr;

	// Token: 0x04000622 RID: 1570
	protected static VerifyTokenCompleteDelegateWrapper selfInstance;

	// Token: 0x04000623 RID: 1571
	private VerifyTokenCompleteDelegateWrapper.SwigDelegateVerifyTokenCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000624 RID: 1572
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003F7 RID: 1015
	// (Invoke) Token: 0x06004967 RID: 18791
	public delegate void SwigDelegateVerifyTokenCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
