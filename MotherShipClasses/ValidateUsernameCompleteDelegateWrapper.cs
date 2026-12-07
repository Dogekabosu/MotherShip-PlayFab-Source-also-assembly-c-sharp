using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020002C7 RID: 711
public class ValidateUsernameCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060043D7 RID: 17367 RVA: 0x00071BD7 File Offset: 0x0006FDD7
	internal ValidateUsernameCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ValidateUsernameCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060043D8 RID: 17368 RVA: 0x00071BF3 File Offset: 0x0006FDF3
	internal static HandleRef getCPtr(ValidateUsernameCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060043D9 RID: 17369 RVA: 0x00071C0A File Offset: 0x0006FE0A
	internal static HandleRef swigRelease(ValidateUsernameCompleteDelegateWrapper obj)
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

	// Token: 0x060043DA RID: 17370 RVA: 0x00071C44 File Offset: 0x0006FE44
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ValidateUsernameCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060043DB RID: 17371 RVA: 0x00071CC4 File Offset: 0x0006FEC4
	public ValidateUsernameCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ValidateUsernameCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060043DC RID: 17372 RVA: 0x00071CE5 File Offset: 0x0006FEE5
	private void SwigDirectorConnect()
	{
		ValidateUsernameCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ValidateUsernameCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ValidateUsernameCompleteDelegateWrapper.SwigDelegateValidateUsernameCompleteDelegateWrapper_0(ValidateUsernameCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ValidateUsernameCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060043DD RID: 17373 RVA: 0x00071D24 File Offset: 0x0006FF24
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ValidateUsernameCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060043DE RID: 17374 RVA: 0x00071DF1 File Offset: 0x0006FFF1
	[MonoPInvokeCallback(typeof(ValidateUsernameCompleteDelegateWrapper.SwigDelegateValidateUsernameCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ValidateUsernameCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400061A RID: 1562
	private HandleRef swigCPtr;

	// Token: 0x0400061B RID: 1563
	protected static ValidateUsernameCompleteDelegateWrapper selfInstance;

	// Token: 0x0400061C RID: 1564
	private ValidateUsernameCompleteDelegateWrapper.SwigDelegateValidateUsernameCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400061D RID: 1565
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003F6 RID: 1014
	// (Invoke) Token: 0x06004963 RID: 18787
	public delegate void SwigDelegateValidateUsernameCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
