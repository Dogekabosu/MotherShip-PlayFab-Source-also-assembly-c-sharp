using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200016D RID: 365
public class LockProgressionTreeNodeAutomationCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06001146 RID: 4422 RVA: 0x00035E8C File Offset: 0x0003408C
	internal LockProgressionTreeNodeAutomationCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.LockProgressionTreeNodeAutomationCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06001147 RID: 4423 RVA: 0x00035EA8 File Offset: 0x000340A8
	internal static HandleRef getCPtr(LockProgressionTreeNodeAutomationCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06001148 RID: 4424 RVA: 0x00035EBF File Offset: 0x000340BF
	internal static HandleRef swigRelease(LockProgressionTreeNodeAutomationCompleteDelegateWrapper obj)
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

	// Token: 0x06001149 RID: 4425 RVA: 0x00035EF8 File Offset: 0x000340F8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_LockProgressionTreeNodeAutomationCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600114A RID: 4426 RVA: 0x00035F78 File Offset: 0x00034178
	public LockProgressionTreeNodeAutomationCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_LockProgressionTreeNodeAutomationCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x0600114B RID: 4427 RVA: 0x00035F99 File Offset: 0x00034199
	private void SwigDirectorConnect()
	{
		LockProgressionTreeNodeAutomationCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", LockProgressionTreeNodeAutomationCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new LockProgressionTreeNodeAutomationCompleteDelegateWrapper.SwigDelegateLockProgressionTreeNodeAutomationCompleteDelegateWrapper_0(LockProgressionTreeNodeAutomationCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.LockProgressionTreeNodeAutomationCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x0600114C RID: 4428 RVA: 0x00035FD8 File Offset: 0x000341D8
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(LockProgressionTreeNodeAutomationCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x0600114D RID: 4429 RVA: 0x000360A5 File Offset: 0x000342A5
	[MonoPInvokeCallback(typeof(LockProgressionTreeNodeAutomationCompleteDelegateWrapper.SwigDelegateLockProgressionTreeNodeAutomationCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		LockProgressionTreeNodeAutomationCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000349 RID: 841
	private HandleRef swigCPtr;

	// Token: 0x0400034A RID: 842
	protected static LockProgressionTreeNodeAutomationCompleteDelegateWrapper selfInstance;

	// Token: 0x0400034B RID: 843
	private LockProgressionTreeNodeAutomationCompleteDelegateWrapper.SwigDelegateLockProgressionTreeNodeAutomationCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400034C RID: 844
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000382 RID: 898
	// (Invoke) Token: 0x0600471E RID: 18206
	public delegate void SwigDelegateLockProgressionTreeNodeAutomationCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
