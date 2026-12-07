using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200004A RID: 74
public class CreateOfferBindingCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060003D1 RID: 977 RVA: 0x0000D0E5 File Offset: 0x0000B2E5
	internal CreateOfferBindingCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateOfferBindingCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060003D2 RID: 978 RVA: 0x0000D101 File Offset: 0x0000B301
	internal static HandleRef getCPtr(CreateOfferBindingCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060003D3 RID: 979 RVA: 0x0000D118 File Offset: 0x0000B318
	internal static HandleRef swigRelease(CreateOfferBindingCompleteDelegateWrapper obj)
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

	// Token: 0x060003D4 RID: 980 RVA: 0x0000D150 File Offset: 0x0000B350
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateOfferBindingCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060003D5 RID: 981 RVA: 0x0000D1D0 File Offset: 0x0000B3D0
	public CreateOfferBindingCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_CreateOfferBindingCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060003D6 RID: 982 RVA: 0x0000D1F1 File Offset: 0x0000B3F1
	private void SwigDirectorConnect()
	{
		CreateOfferBindingCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", CreateOfferBindingCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new CreateOfferBindingCompleteDelegateWrapper.SwigDelegateCreateOfferBindingCompleteDelegateWrapper_0(CreateOfferBindingCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.CreateOfferBindingCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060003D7 RID: 983 RVA: 0x0000D230 File Offset: 0x0000B430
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(CreateOfferBindingCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060003D8 RID: 984 RVA: 0x0000D2FD File Offset: 0x0000B4FD
	[MonoPInvokeCallback(typeof(CreateOfferBindingCompleteDelegateWrapper.SwigDelegateCreateOfferBindingCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		CreateOfferBindingCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040000A6 RID: 166
	private HandleRef swigCPtr;

	// Token: 0x040000A7 RID: 167
	protected static CreateOfferBindingCompleteDelegateWrapper selfInstance;

	// Token: 0x040000A8 RID: 168
	private CreateOfferBindingCompleteDelegateWrapper.SwigDelegateCreateOfferBindingCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040000A9 RID: 169
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000313 RID: 787
	// (Invoke) Token: 0x0600454C RID: 17740
	public delegate void SwigDelegateCreateOfferBindingCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
