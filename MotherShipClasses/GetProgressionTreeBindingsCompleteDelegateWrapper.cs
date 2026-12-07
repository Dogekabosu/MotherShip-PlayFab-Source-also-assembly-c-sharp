using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020000DE RID: 222
public class GetProgressionTreeBindingsCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000A1B RID: 2587 RVA: 0x00020918 File Offset: 0x0001EB18
	internal GetProgressionTreeBindingsCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetProgressionTreeBindingsCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000A1C RID: 2588 RVA: 0x00020934 File Offset: 0x0001EB34
	internal static HandleRef getCPtr(GetProgressionTreeBindingsCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000A1D RID: 2589 RVA: 0x0002094B File Offset: 0x0001EB4B
	internal static HandleRef swigRelease(GetProgressionTreeBindingsCompleteDelegateWrapper obj)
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

	// Token: 0x06000A1E RID: 2590 RVA: 0x00020984 File Offset: 0x0001EB84
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetProgressionTreeBindingsCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000A1F RID: 2591 RVA: 0x00020A04 File Offset: 0x0001EC04
	public GetProgressionTreeBindingsCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_GetProgressionTreeBindingsCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000A20 RID: 2592 RVA: 0x00020A25 File Offset: 0x0001EC25
	private void SwigDirectorConnect()
	{
		GetProgressionTreeBindingsCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", GetProgressionTreeBindingsCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new GetProgressionTreeBindingsCompleteDelegateWrapper.SwigDelegateGetProgressionTreeBindingsCompleteDelegateWrapper_0(GetProgressionTreeBindingsCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.GetProgressionTreeBindingsCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000A21 RID: 2593 RVA: 0x00020A64 File Offset: 0x0001EC64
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(GetProgressionTreeBindingsCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000A22 RID: 2594 RVA: 0x00020B31 File Offset: 0x0001ED31
	[MonoPInvokeCallback(typeof(GetProgressionTreeBindingsCompleteDelegateWrapper.SwigDelegateGetProgressionTreeBindingsCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		GetProgressionTreeBindingsCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000212 RID: 530
	private HandleRef swigCPtr;

	// Token: 0x04000213 RID: 531
	protected static GetProgressionTreeBindingsCompleteDelegateWrapper selfInstance;

	// Token: 0x04000214 RID: 532
	private GetProgressionTreeBindingsCompleteDelegateWrapper.SwigDelegateGetProgressionTreeBindingsCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000215 RID: 533
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200034A RID: 842
	// (Invoke) Token: 0x0600462A RID: 17962
	public delegate void SwigDelegateGetProgressionTreeBindingsCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
