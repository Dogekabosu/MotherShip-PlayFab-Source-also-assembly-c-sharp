using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000057 RID: 87
public class CreateProgressionTreeBindingsCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000495 RID: 1173 RVA: 0x0000F2B7 File Offset: 0x0000D4B7
	internal CreateProgressionTreeBindingsCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateProgressionTreeBindingsCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000496 RID: 1174 RVA: 0x0000F2D3 File Offset: 0x0000D4D3
	internal static HandleRef getCPtr(CreateProgressionTreeBindingsCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000497 RID: 1175 RVA: 0x0000F2EA File Offset: 0x0000D4EA
	internal static HandleRef swigRelease(CreateProgressionTreeBindingsCompleteDelegateWrapper obj)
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

	// Token: 0x06000498 RID: 1176 RVA: 0x0000F324 File Offset: 0x0000D524
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateProgressionTreeBindingsCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000499 RID: 1177 RVA: 0x0000F3A4 File Offset: 0x0000D5A4
	public CreateProgressionTreeBindingsCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_CreateProgressionTreeBindingsCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x0600049A RID: 1178 RVA: 0x0000F3C5 File Offset: 0x0000D5C5
	private void SwigDirectorConnect()
	{
		CreateProgressionTreeBindingsCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", CreateProgressionTreeBindingsCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new CreateProgressionTreeBindingsCompleteDelegateWrapper.SwigDelegateCreateProgressionTreeBindingsCompleteDelegateWrapper_0(CreateProgressionTreeBindingsCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.CreateProgressionTreeBindingsCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x0600049B RID: 1179 RVA: 0x0000F404 File Offset: 0x0000D604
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(CreateProgressionTreeBindingsCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x0600049C RID: 1180 RVA: 0x0000F4D1 File Offset: 0x0000D6D1
	[MonoPInvokeCallback(typeof(CreateProgressionTreeBindingsCompleteDelegateWrapper.SwigDelegateCreateProgressionTreeBindingsCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		CreateProgressionTreeBindingsCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040000E1 RID: 225
	private HandleRef swigCPtr;

	// Token: 0x040000E2 RID: 226
	protected static CreateProgressionTreeBindingsCompleteDelegateWrapper selfInstance;

	// Token: 0x040000E3 RID: 227
	private CreateProgressionTreeBindingsCompleteDelegateWrapper.SwigDelegateCreateProgressionTreeBindingsCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040000E4 RID: 228
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000318 RID: 792
	// (Invoke) Token: 0x06004560 RID: 17760
	public delegate void SwigDelegateCreateProgressionTreeBindingsCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
