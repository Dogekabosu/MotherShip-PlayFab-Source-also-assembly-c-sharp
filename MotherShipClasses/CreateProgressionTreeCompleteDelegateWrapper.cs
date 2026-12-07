using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000059 RID: 89
public class CreateProgressionTreeCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060004AE RID: 1198 RVA: 0x0000F76C File Offset: 0x0000D96C
	internal CreateProgressionTreeCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateProgressionTreeCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060004AF RID: 1199 RVA: 0x0000F788 File Offset: 0x0000D988
	internal static HandleRef getCPtr(CreateProgressionTreeCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060004B0 RID: 1200 RVA: 0x0000F79F File Offset: 0x0000D99F
	internal static HandleRef swigRelease(CreateProgressionTreeCompleteDelegateWrapper obj)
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

	// Token: 0x060004B1 RID: 1201 RVA: 0x0000F7D8 File Offset: 0x0000D9D8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateProgressionTreeCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060004B2 RID: 1202 RVA: 0x0000F858 File Offset: 0x0000DA58
	public CreateProgressionTreeCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_CreateProgressionTreeCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060004B3 RID: 1203 RVA: 0x0000F879 File Offset: 0x0000DA79
	private void SwigDirectorConnect()
	{
		CreateProgressionTreeCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", CreateProgressionTreeCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new CreateProgressionTreeCompleteDelegateWrapper.SwigDelegateCreateProgressionTreeCompleteDelegateWrapper_0(CreateProgressionTreeCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.CreateProgressionTreeCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060004B4 RID: 1204 RVA: 0x0000F8B8 File Offset: 0x0000DAB8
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(CreateProgressionTreeCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060004B5 RID: 1205 RVA: 0x0000F985 File Offset: 0x0000DB85
	[MonoPInvokeCallback(typeof(CreateProgressionTreeCompleteDelegateWrapper.SwigDelegateCreateProgressionTreeCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		CreateProgressionTreeCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040000E6 RID: 230
	private HandleRef swigCPtr;

	// Token: 0x040000E7 RID: 231
	protected static CreateProgressionTreeCompleteDelegateWrapper selfInstance;

	// Token: 0x040000E8 RID: 232
	private CreateProgressionTreeCompleteDelegateWrapper.SwigDelegateCreateProgressionTreeCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040000E9 RID: 233
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000319 RID: 793
	// (Invoke) Token: 0x06004564 RID: 17764
	public delegate void SwigDelegateCreateProgressionTreeCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
