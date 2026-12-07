using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020001B0 RID: 432
public class MothershipRefreshIAPCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060031D4 RID: 12756 RVA: 0x0004279A File Offset: 0x0004099A
	internal MothershipRefreshIAPCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.MothershipRefreshIAPCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060031D5 RID: 12757 RVA: 0x000427B6 File Offset: 0x000409B6
	internal static HandleRef getCPtr(MothershipRefreshIAPCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060031D6 RID: 12758 RVA: 0x000427CD File Offset: 0x000409CD
	internal static HandleRef swigRelease(MothershipRefreshIAPCompleteDelegateWrapper obj)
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

	// Token: 0x060031D7 RID: 12759 RVA: 0x00042804 File Offset: 0x00040A04
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipRefreshIAPCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060031D8 RID: 12760 RVA: 0x00042884 File Offset: 0x00040A84
	public MothershipRefreshIAPCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_MothershipRefreshIAPCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060031D9 RID: 12761 RVA: 0x000428A5 File Offset: 0x00040AA5
	private void SwigDirectorConnect()
	{
		MothershipRefreshIAPCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", MothershipRefreshIAPCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new MothershipRefreshIAPCompleteDelegateWrapper.SwigDelegateMothershipRefreshIAPCompleteDelegateWrapper_0(MothershipRefreshIAPCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.MothershipRefreshIAPCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060031DA RID: 12762 RVA: 0x000428E4 File Offset: 0x00040AE4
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(MothershipRefreshIAPCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060031DB RID: 12763 RVA: 0x000429B1 File Offset: 0x00040BB1
	[MonoPInvokeCallback(typeof(MothershipRefreshIAPCompleteDelegateWrapper.SwigDelegateMothershipRefreshIAPCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		MothershipRefreshIAPCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040003E3 RID: 995
	private HandleRef swigCPtr;

	// Token: 0x040003E4 RID: 996
	protected static MothershipRefreshIAPCompleteDelegateWrapper selfInstance;

	// Token: 0x040003E5 RID: 997
	private MothershipRefreshIAPCompleteDelegateWrapper.SwigDelegateMothershipRefreshIAPCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040003E6 RID: 998
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000391 RID: 913
	// (Invoke) Token: 0x06004783 RID: 18307
	public delegate void SwigDelegateMothershipRefreshIAPCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
