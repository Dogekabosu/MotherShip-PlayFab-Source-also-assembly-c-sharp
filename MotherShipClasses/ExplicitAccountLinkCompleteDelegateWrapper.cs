using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020000A1 RID: 161
public class ExplicitAccountLinkCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x0600079E RID: 1950 RVA: 0x00018BBD File Offset: 0x00016DBD
	internal ExplicitAccountLinkCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ExplicitAccountLinkCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600079F RID: 1951 RVA: 0x00018BD9 File Offset: 0x00016DD9
	internal static HandleRef getCPtr(ExplicitAccountLinkCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060007A0 RID: 1952 RVA: 0x00018BF0 File Offset: 0x00016DF0
	internal static HandleRef swigRelease(ExplicitAccountLinkCompleteDelegateWrapper obj)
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

	// Token: 0x060007A1 RID: 1953 RVA: 0x00018C28 File Offset: 0x00016E28
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ExplicitAccountLinkCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060007A2 RID: 1954 RVA: 0x00018CA8 File Offset: 0x00016EA8
	public ExplicitAccountLinkCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ExplicitAccountLinkCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060007A3 RID: 1955 RVA: 0x00018CC9 File Offset: 0x00016EC9
	private void SwigDirectorConnect()
	{
		ExplicitAccountLinkCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ExplicitAccountLinkCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ExplicitAccountLinkCompleteDelegateWrapper.SwigDelegateExplicitAccountLinkCompleteDelegateWrapper_0(ExplicitAccountLinkCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ExplicitAccountLinkCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060007A4 RID: 1956 RVA: 0x00018D08 File Offset: 0x00016F08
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ExplicitAccountLinkCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060007A5 RID: 1957 RVA: 0x00018DD5 File Offset: 0x00016FD5
	[MonoPInvokeCallback(typeof(ExplicitAccountLinkCompleteDelegateWrapper.SwigDelegateExplicitAccountLinkCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ExplicitAccountLinkCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000183 RID: 387
	private HandleRef swigCPtr;

	// Token: 0x04000184 RID: 388
	protected static ExplicitAccountLinkCompleteDelegateWrapper selfInstance;

	// Token: 0x04000185 RID: 389
	private ExplicitAccountLinkCompleteDelegateWrapper.SwigDelegateExplicitAccountLinkCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000186 RID: 390
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000335 RID: 821
	// (Invoke) Token: 0x060045D4 RID: 17876
	public delegate void SwigDelegateExplicitAccountLinkCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
