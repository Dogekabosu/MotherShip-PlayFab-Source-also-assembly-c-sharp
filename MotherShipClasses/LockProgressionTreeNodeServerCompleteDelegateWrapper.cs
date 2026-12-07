using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200016F RID: 367
public class LockProgressionTreeNodeServerCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06001163 RID: 4451 RVA: 0x000363AA File Offset: 0x000345AA
	internal LockProgressionTreeNodeServerCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.LockProgressionTreeNodeServerCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06001164 RID: 4452 RVA: 0x000363C6 File Offset: 0x000345C6
	internal static HandleRef getCPtr(LockProgressionTreeNodeServerCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06001165 RID: 4453 RVA: 0x000363DD File Offset: 0x000345DD
	internal static HandleRef swigRelease(LockProgressionTreeNodeServerCompleteDelegateWrapper obj)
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

	// Token: 0x06001166 RID: 4454 RVA: 0x00036414 File Offset: 0x00034614
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_LockProgressionTreeNodeServerCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06001167 RID: 4455 RVA: 0x00036494 File Offset: 0x00034694
	public LockProgressionTreeNodeServerCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_LockProgressionTreeNodeServerCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06001168 RID: 4456 RVA: 0x000364B5 File Offset: 0x000346B5
	private void SwigDirectorConnect()
	{
		LockProgressionTreeNodeServerCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", LockProgressionTreeNodeServerCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new LockProgressionTreeNodeServerCompleteDelegateWrapper.SwigDelegateLockProgressionTreeNodeServerCompleteDelegateWrapper_0(LockProgressionTreeNodeServerCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.LockProgressionTreeNodeServerCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06001169 RID: 4457 RVA: 0x000364F4 File Offset: 0x000346F4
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(LockProgressionTreeNodeServerCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x0600116A RID: 4458 RVA: 0x000365C1 File Offset: 0x000347C1
	[MonoPInvokeCallback(typeof(LockProgressionTreeNodeServerCompleteDelegateWrapper.SwigDelegateLockProgressionTreeNodeServerCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		LockProgressionTreeNodeServerCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400034E RID: 846
	private HandleRef swigCPtr;

	// Token: 0x0400034F RID: 847
	protected static LockProgressionTreeNodeServerCompleteDelegateWrapper selfInstance;

	// Token: 0x04000350 RID: 848
	private LockProgressionTreeNodeServerCompleteDelegateWrapper.SwigDelegateLockProgressionTreeNodeServerCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000351 RID: 849
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000383 RID: 899
	// (Invoke) Token: 0x06004722 RID: 18210
	public delegate void SwigDelegateLockProgressionTreeNodeServerCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
