using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000027 RID: 39
public class ChangeCommitStatusOfOfferBindingsCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000235 RID: 565 RVA: 0x00008254 File Offset: 0x00006454
	internal ChangeCommitStatusOfOfferBindingsCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ChangeCommitStatusOfOfferBindingsCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000236 RID: 566 RVA: 0x00008270 File Offset: 0x00006470
	internal static HandleRef getCPtr(ChangeCommitStatusOfOfferBindingsCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000237 RID: 567 RVA: 0x00008287 File Offset: 0x00006487
	internal static HandleRef swigRelease(ChangeCommitStatusOfOfferBindingsCompleteDelegateWrapper obj)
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

	// Token: 0x06000238 RID: 568 RVA: 0x000082C0 File Offset: 0x000064C0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ChangeCommitStatusOfOfferBindingsCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000239 RID: 569 RVA: 0x00008340 File Offset: 0x00006540
	public ChangeCommitStatusOfOfferBindingsCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ChangeCommitStatusOfOfferBindingsCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x0600023A RID: 570 RVA: 0x00008361 File Offset: 0x00006561
	private void SwigDirectorConnect()
	{
		ChangeCommitStatusOfOfferBindingsCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ChangeCommitStatusOfOfferBindingsCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ChangeCommitStatusOfOfferBindingsCompleteDelegateWrapper.SwigDelegateChangeCommitStatusOfOfferBindingsCompleteDelegateWrapper_0(ChangeCommitStatusOfOfferBindingsCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ChangeCommitStatusOfOfferBindingsCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x0600023B RID: 571 RVA: 0x000083A0 File Offset: 0x000065A0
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ChangeCommitStatusOfOfferBindingsCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x0600023C RID: 572 RVA: 0x0000846D File Offset: 0x0000666D
	[MonoPInvokeCallback(typeof(ChangeCommitStatusOfOfferBindingsCompleteDelegateWrapper.SwigDelegateChangeCommitStatusOfOfferBindingsCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ChangeCommitStatusOfOfferBindingsCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000057 RID: 87
	private HandleRef swigCPtr;

	// Token: 0x04000058 RID: 88
	protected static ChangeCommitStatusOfOfferBindingsCompleteDelegateWrapper selfInstance;

	// Token: 0x04000059 RID: 89
	private ChangeCommitStatusOfOfferBindingsCompleteDelegateWrapper.SwigDelegateChangeCommitStatusOfOfferBindingsCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400005A RID: 90
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000305 RID: 773
	// (Invoke) Token: 0x06004512 RID: 17682
	public delegate void SwigDelegateChangeCommitStatusOfOfferBindingsCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
