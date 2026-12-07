using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200005A RID: 90
public class CreateProgressionTreeNodeCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060004B7 RID: 1207 RVA: 0x0000F9F0 File Offset: 0x0000DBF0
	internal CreateProgressionTreeNodeCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateProgressionTreeNodeCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060004B8 RID: 1208 RVA: 0x0000FA0C File Offset: 0x0000DC0C
	internal static HandleRef getCPtr(CreateProgressionTreeNodeCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060004B9 RID: 1209 RVA: 0x0000FA23 File Offset: 0x0000DC23
	internal static HandleRef swigRelease(CreateProgressionTreeNodeCompleteDelegateWrapper obj)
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

	// Token: 0x060004BA RID: 1210 RVA: 0x0000FA5C File Offset: 0x0000DC5C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateProgressionTreeNodeCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060004BB RID: 1211 RVA: 0x0000FADC File Offset: 0x0000DCDC
	public CreateProgressionTreeNodeCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_CreateProgressionTreeNodeCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060004BC RID: 1212 RVA: 0x0000FAFD File Offset: 0x0000DCFD
	private void SwigDirectorConnect()
	{
		CreateProgressionTreeNodeCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", CreateProgressionTreeNodeCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new CreateProgressionTreeNodeCompleteDelegateWrapper.SwigDelegateCreateProgressionTreeNodeCompleteDelegateWrapper_0(CreateProgressionTreeNodeCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.CreateProgressionTreeNodeCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060004BD RID: 1213 RVA: 0x0000FB3C File Offset: 0x0000DD3C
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(CreateProgressionTreeNodeCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060004BE RID: 1214 RVA: 0x0000FC09 File Offset: 0x0000DE09
	[MonoPInvokeCallback(typeof(CreateProgressionTreeNodeCompleteDelegateWrapper.SwigDelegateCreateProgressionTreeNodeCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		CreateProgressionTreeNodeCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040000EA RID: 234
	private HandleRef swigCPtr;

	// Token: 0x040000EB RID: 235
	protected static CreateProgressionTreeNodeCompleteDelegateWrapper selfInstance;

	// Token: 0x040000EC RID: 236
	private CreateProgressionTreeNodeCompleteDelegateWrapper.SwigDelegateCreateProgressionTreeNodeCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040000ED RID: 237
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200031A RID: 794
	// (Invoke) Token: 0x06004568 RID: 17768
	public delegate void SwigDelegateCreateProgressionTreeNodeCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
