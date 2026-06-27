using System.Runtime.InteropServices;

namespace GraphwarSFX;

public static unsafe class JavaAgent
{
	private static readonly byte[] _setExplosion = "setExplosion"u8.ToArray();
	private static readonly byte[] _setAlive = "setAlive"u8.ToArray();
	private static readonly byte[] _processFunction = "processFunction"u8.ToArray();

	private static readonly List<byte[]> _interceptedClasses =
	[
		"LGraphwar/Obstacle;"u8.ToArray(),
		"LGraphwar/GameData;"u8.ToArray(),
		"LGraphwar/Soldier;"u8.ToArray()
	];
	private static readonly List<byte[]> _interceptedMethods =
	[
		_setExplosion,
		_setAlive,
		_processFunction
	];

	//	[UnsafeAccessor(UnsafeAccessorKind.StaticMethod, Name = "System.SpanHelpers.IndexOfNullByte")]
	//	private static extern int IndexOfNullByte(byte* str);
	//	[UnsafeAccessor(UnsafeAccessorKind.StaticMethod, Name = "System.SpanHelpers.SequenceEqual")]
	//	private static extern bool SequenceEqual(ref byte first, ref byte second, nuint length);

	private static bool SequenceEqual(byte* first, ReadOnlySpan<byte> second)
	{
		if (first == null) return false;

		ReadOnlySpan<byte> span = MemoryMarshal.CreateReadOnlySpanFromNullTerminated(first);
		return span.SequenceEqual(second);
	}
	private static bool SequenceEqualInList(List<byte[]> list, byte* value)
	{
		foreach (byte[] item in list)
		{
			if (SequenceEqual(value, item)) return true;
		}
		return false;
	}

	[UnmanagedCallersOnly(CallConvs = [typeof(JNICall)], EntryPoint = "Agent_OnLoad")]
	public static JInt OnLoad(JavaVM* vm, byte* options, void* reserved)
	{
		return StartCore(vm, options, reserved);
	}
	[UnmanagedCallersOnly(CallConvs = [typeof(JNICall)], EntryPoint = "Agent_OnAttach")]
	public static JInt OnAttach(JavaVM* vm, byte* options, void* reserved)
	{
		return StartCore(vm, options, reserved);
	}
	private static JInt StartCore(JavaVM* vm, byte* options, void* reserved)
	{
		GraphwarSFXService service = GraphwarSFXService.Instance;
		service.Log($"Attaching agent...");

		JVMTIEnv* jvmti = null;
		JNIResult result = (JNIResult)vm->Functions->GetEnv(vm, (void**)&jvmti, (int)JVMTIVersion.JVMTI_VERSION_1_2);

		if (result < JNIResult.OK || jvmti == null)
		{
			service.Log($"Failed to attach agent with error {result}");
			return (JInt)JNIResult.ERR;
		}

		UInt128 capabilities = 0;
		capabilities |= 1 << 19; // can_generate_breakpoint_events 
		capabilities |= 1 << 14; // can_access_local_variables 

		JVMTIError capError = jvmti->Functions->AddCapabilities(jvmti, &capabilities);
		if (capError != JVMTIError.NONE)
		{
			service.Log($"Failed to add capabilities with error {capError}");
			return (JInt)JNIResult.ERR;
		}

		JVMTIEventCallbacks callbacks = new()
		{
			//MethodEntry = &OnMethodEntry,
			ClassPrepare = &OnClassPrepare,
			Breakpoint = &OnBreakpoint
		};

		jvmti->Functions->SetEventCallbacks(jvmti, &callbacks, sizeof(JVMTIEventCallbacks));
		jvmti->Functions->SetEventNotificationMode(jvmti, JVMTIEventMode.ENABLE, JVMTIEvent.CLASS_PREPARE, 0);
		jvmti->Functions->SetEventNotificationMode(jvmti, JVMTIEventMode.ENABLE, JVMTIEvent.BREAKPOINT, 0);

		service.Log("Agent attached successfully.");
		return (JInt)JNIResult.OK;
	}

	[UnmanagedCallersOnly(EntryPoint = "OnBreakpoint", CallConvs = [typeof(JNICall)])]
	private static void OnBreakpoint(JVMTIEnv* jvmtiEnv, JNIEnv* jniEnv, JThread thread, JMethodID methodID, JLocation location)
	{
		GraphwarSFXService service = GraphwarSFXService.Instance;

		byte* methodName = null;
		JVMTIError error = jvmtiEnv->Functions->GetMethodName(jvmtiEnv, methodID, &methodName, null, null);
		if (error != JVMTIError.NONE)
		{
			service.Log($"Failed to get method name with error {error}");
			return;
		}

		service.LogDebug($"Breakpoint hit in method: {Marshal.PtrToStringAnsi((IntPtr)methodName)}");

		if (SequenceEqual(methodName, _setAlive))
		{
			JInt isAlive = default;
			JVMTIError isAliveResult = jvmtiEnv->Functions->GetLocalInt(jvmtiEnv, thread, 0, 1, &isAlive);
			if (isAliveResult != JVMTIError.NONE)
			{
				service.Log($"Failed to get local int with error {isAliveResult}");
				goto End;
			}

			service.LogDebug($"setAlive {isAlive}");

			if (isAlive != 0) goto End;

			service.SendEvent(new SoldierDeathEvent());
		}
		else if (SequenceEqual(methodName, _setExplosion))
		{
			JInt x = default;
			JInt y = default;
			JInt radius = default;

			JVMTIError result = default; // if there is any error, the result will be non-zero so or it with the result (i dont wanna write 3 ifs)
			result |= jvmtiEnv->Functions->GetLocalInt(jvmtiEnv, thread, 0, 1, &x);
			result |= jvmtiEnv->Functions->GetLocalInt(jvmtiEnv, thread, 0, 2, &y);
			result |= jvmtiEnv->Functions->GetLocalInt(jvmtiEnv, thread, 0, 3, &radius);

			if (result != JVMTIError.NONE)
			{
				service.Log($"Failed to get local int with error in setExplosion");
				goto End;
			}

			service.LogDebug($"setExplosion {x}, {y}, {radius}");

			service.SendEvent(new ExplosionEvent(x, y, radius));
		}
		else if (SequenceEqual(methodName, _processFunction))
		{
			service.SendEvent(new ShootEvent());
		}

	End:
		jvmtiEnv->Functions->Deallocate(jvmtiEnv, methodName);
	}
	[UnmanagedCallersOnly(EntryPoint = "OnClassPrepare", CallConvs = [typeof(JNICall)])]
	private static void OnClassPrepare(JVMTIEnv* jvmtiEnv, JNIEnv* jniEnv, JThread thread, JClass @class)
	{
		GraphwarSFXService service = GraphwarSFXService.Instance;

		byte* classSignature = null;
		JVMTIError signatureError = jvmtiEnv->Functions->GetClassSignature(jvmtiEnv, @class, &classSignature, null);
		if (signatureError != JVMTIError.NONE)
		{
			service.Log($"Failed to get class signature with error {signatureError}");
			return;
		}

		if (!SequenceEqualInList(_interceptedClasses, classSignature)) goto End;

		JInt methodCount = 0;
		JMethodID* methods = null;

		JVMTIError methodsError = jvmtiEnv->Functions->GetClassMethods(jvmtiEnv, @class, &methodCount, &methods);
		if (methodsError != JVMTIError.NONE)
		{
			service.Log($"Failed to get class methods with error {methodsError}");
			goto End;
		}

		for (int i = 0; i < methodCount; i++)
		{
			JMethodID methodId = methods[i];

			byte* methodName = null;
			JVMTIError nameError = jvmtiEnv->Functions->GetMethodName(jvmtiEnv, methodId, &methodName, null, null);
			if (nameError != JVMTIError.NONE)
			{
				service.Log($"Failed to get method name with error {nameError}");
				continue;
			}

			if (SequenceEqualInList(_interceptedMethods, methodName))
			{
				jvmtiEnv->Functions->SetBreakpoint(jvmtiEnv, methodId, 0);
				break;
			}

			jvmtiEnv->Functions->Deallocate(jvmtiEnv, methodName);
		}
		jvmtiEnv->Functions->Deallocate(jvmtiEnv, (byte*)methods);

	End:
		jvmtiEnv->Functions->Deallocate(jvmtiEnv, classSignature);
	}
}
