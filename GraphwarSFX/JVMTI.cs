using System.Runtime.InteropServices;

namespace GraphwarSFX;

public enum JVMTIVersion
{
	JVMTI_VERSION_1 = 0x30010000,
	JVMTI_VERSION_1_0 = 0x30010000,
	JVMTI_VERSION_1_1 = 0x30010100,
	JVMTI_VERSION_1_2 = 0x30010200,

	JVMTI_VERSION = 0x30000000 + (1 * 0x10000) + (2 * 0x100) + 1  /* version: 1.2.1 */
}
[StructLayout(LayoutKind.Sequential)]
public unsafe struct JVMTIEnv
{
	public JVMTIInterface* Functions;
}
public enum JVMTIError
{
	NONE = 0,
	INVALID_THREAD = 10,
	INVALID_THREAD_GROUP = 11,
	INVALID_PRIORITY = 12,
	THREAD_NOT_SUSPENDED = 13,
	THREAD_SUSPENDED = 14,
	THREAD_NOT_ALIVE = 15,
	INVALID_OBJECT = 20,
	INVALID_CLASS = 21,
	CLASS_NOT_PREPARED = 22,
	INVALID_METHODID = 23,
	INVALID_LOCATION = 24,
	INVALID_FIELDID = 25,
	NO_MORE_FRAMES = 31,
	OPAQUE_FRAME = 32,
	TYPE_MISMATCH = 34,
	INVALID_SLOT = 35,
	DUPLICATE = 40,
	NOT_FOUND = 41,
	INVALID_MONITOR = 50,
	NOT_MONITOR_OWNER = 51,
	INTERRUPT = 52,
	INVALID_CLASS_FORMAT = 60,
	CIRCULAR_CLASS_DEFINITION = 61,
	FAILS_VERIFICATION = 62,
	UNSUPPORTED_REDEFINITION_METHOD_ADDED = 63,
	UNSUPPORTED_REDEFINITION_SCHEMA_CHANGED = 64,
	INVALID_TYPESTATE = 65,
	UNSUPPORTED_REDEFINITION_HIERARCHY_CHANGED = 66,
	UNSUPPORTED_REDEFINITION_METHOD_DELETED = 67,
	UNSUPPORTED_VERSION = 68,
	NAMES_DONT_MATCH = 69,
	UNSUPPORTED_REDEFINITION_CLASS_MODIFIERS_CHANGED = 70,
	UNSUPPORTED_REDEFINITION_METHOD_MODIFIERS_CHANGED = 71,
	UNMODIFIABLE_CLASS = 79,
	NOT_AVAILABLE = 98,
	MUST_POSSESS_CAPABILITY = 99,
	NULL_POINTER = 100,
	ABSENT_INFORMATION = 101,
	INVALID_EVENT_TYPE = 102,
	ILLEGAL_ARGUMENT = 103,
	NATIVE_METHOD = 104,
	CLASS_LOADER_UNSUPPORTED = 106,
	OUT_OF_MEMORY = 110,
	ACCESS_DENIED = 111,
	WRONG_PHASE = 112,
	INTERNAL = 113,
	UNATTACHED_THREAD = 115,
	INVALID_ENVIRONMENT = 116,
	MAX = 116
}

public enum JVMTIEventMode
{
	ENABLE = 1,
	DISABLE = 0
}
public enum JVMTIEvent
{
	MIN_EVENT_TYPE_VAL = 50,
	VM_INIT = 50,
	VM_DEATH = 51,
	THREAD_START = 52,
	THREAD_END = 53,
	CLASS_FILE_LOAD_HOOK = 54,
	CLASS_LOAD = 55,
	CLASS_PREPARE = 56,
	VM_START = 57,
	EXCEPTION = 58,
	EXCEPTION_CATCH = 59,
	SINGLE_STEP = 60,
	FRAME_POP = 61,
	BREAKPOINT = 62,
	FIELD_ACCESS = 63,
	FIELD_MODIFICATION = 64,
	METHOD_ENTRY = 65,
	METHOD_EXIT = 66,
	NATIVE_METHOD_BIND = 67,
	COMPILED_METHOD_LOAD = 68,
	COMPILED_METHOD_UNLOAD = 69,
	DYNAMIC_CODE_GENERATED = 70,
	DATA_DUMP_REQUEST = 71,
	MONITOR_WAIT = 73,
	MONITOR_WAITED = 74,
	MONITOR_CONTENDED_ENTER = 75,
	MONITOR_CONTENDED_ENTERED = 76,
	RESOURCE_EXHAUSTED = 80,
	GARBAGE_COLLECTION_START = 81,
	GARBAGE_COLLECTION_FINISH = 82,
	OBJECT_FREE = 83,
	VM_OBJECT_ALLOC = 84,
	MAX_EVENT_TYPE_VAL = 84
}
[StructLayout(LayoutKind.Sequential)]
public unsafe struct JVMTIEventCallbacks
{
	/*   50 : VM Initialization Event */
	public void* VMInit;
	/*   51 : VM Death Event */
	public void* VMDeath;
	/*   52 : Thread Start */
	public void* ThreadStart;
	/*   53 : Thread End */
	public void* ThreadEnd;
	/*   54 : Class File Load Hook */
	public void* ClassFileLoadHook;
	/*   55 : Class Load */
	public void* ClassLoad;
	/*   56 : Class Prepare */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JNIEnv*, JThread, JClass, void> ClassPrepare;
	/*   57 : VM Start Event */
	public void* VMStart;
	/*   58 : Exception */
	public void* Exception;
	/*   59 : Exception Catch */
	public void* ExceptionCatch;
	/*   60 : Single Step */
	public void* SingleStep;
	/*   61 : Frame Pop */
	public void* FramePop;
	/*   62 : Breakpoint */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JNIEnv*, JThread, JMethodID, JLocation, void> Breakpoint;
	/*   63 : Field Access */
	public void* FieldAccess;
	/*   64 : Field Modification */
	public void* FieldModification;
	/*   65 : Method Entry */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JNIEnv*, JThread, JMethodID, void> MethodEntry;
	/*   66 : Method Exit */
	public void* MethodExit;
	/*   67 : Native Method Bind */
	public void* NativeMethodBind;
	/*   68 : Compiled Method Load */
	public void* CompiledMethodLoad;
	/*   69 : Compiled Method Unload */
	public void* CompiledMethodUnload;
	/*   70 : Dynamic Code Generated */
	public void* DynamicCodeGenerated;
	/*   71 : Data Dump Request */
	public void* DataDumpRequest;
	/*   72 */
	public void* reserved72;
	/*   73 : Monitor Wait */
	public void* MonitorWait;
	/*   74 : Monitor Waited */
	public void* MonitorWaited;
	/*   75 : Monitor Contended Enter */
	public void* MonitorContendedEnter;
	/*   76 : Monitor Contended Entered */
	public void* MonitorContendedEntered;
	/*   77 */
	public void* reserved77;
	/*   78 */
	public void* reserved78;
	/*   79 */
	public void* reserved79;
	/*   80 : Resource Exhausted */
	public void* ResourceExhausted;
	/*   81 : Garbage Collection Start */
	public void* GarbageCollectionStart;
	/*   82 : Garbage Collection Finish */
	public void* GarbageCollectionFinish;
	/*   83 : Object Free */
	public void* ObjectFree;
	/*   84 : VM Object Allocation */
	public void* VMObjectAlloc;
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct JVMTIInterface
{
	/* 1 :  RESERVED */
	private void* _reserved1;

	/* 2 : Set Event Notification Mode */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JVMTIEventMode, JVMTIEvent, JThread, JVMTIError> SetEventNotificationMode;

	/* 3 :  RESERVED */
	private void* _reserved3;

	/* 4 : Get All Threads */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JInt*, JThread**, JVMTIError> GetAllThreads;

	/* 5 : Suspend Thread */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, JVMTIError> SuspendThread;

	/* 6 : Resume Thread */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, JVMTIError> ResumeThread;

	/* 7 : Stop Thread */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, JObject, JVMTIError> StopThread;

	/* 8 : Interrupt Thread */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, JVMTIError> InterruptThread;

	/* 9 : Get Thread Info */
	//public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, JVMTIThreadInfo*, JVMTIError> GetThreadInfo;
	private void* _reserved9;

	/* 10 : Get Owned Monitor Info */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, JInt*, JObject**, JVMTIError> GetOwnedMonitorInfo;

	/* 11 : Get Current Contended Monitor */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, JObject*, JVMTIError> GetCurrentContendedMonitor;

	/* 12 : Run Agent Thread */
	//public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, JVMTIStartFunction, void*, JInt, JVMTIError> RunAgentThread;
	private void* _reserved12;

	/* 13 : Get Top Thread Groups */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JInt*, JThreadGroup**, JVMTIError> GetTopThreadGroups;

	/* 14 : Get Thread Group Info */
	//public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThreadGroup, JVMTIThreadGroupInfo*, JVMTIError> GetThreadGroupInfo;
	private void* _reserved14;

	/* 15 : Get Thread Group Children */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThreadGroup, JInt*, JThread**, JInt*, JThreadGroup**, JVMTIError> GetThreadGroupChildren;

	/* 16 : Get Frame Count */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, JInt*, JVMTIError> GetFrameCount;

	/* 17 : Get Thread State */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, JInt*, JVMTIError> GetThreadState;

	/* 18 : Get Current Thread */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread*, JVMTIError> GetCurrentThread;

	/* 19 : Get Frame Location */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, JInt, JMethodID*, JLocation*, JVMTIError> GetFrameLocation;

	/* 20 : Notify Frame Pop */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, JInt, JVMTIError> NotifyFramePop;

	/* 21 : Get Local Variable - Object */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, JInt, JInt, JObject*, JVMTIError> GetLocalObject;

	/* 22 : Get Local Variable - Int */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, JInt, JInt, JInt*, JVMTIError> GetLocalInt;

	/* 23 : Get Local Variable - Long */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, JInt, JInt, JLong*, JVMTIError> GetLocalLong;

	/* 24 : Get Local Variable - Float */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, JInt, JInt, JFloat*, JVMTIError> GetLocalFloat;

	/* 25 : Get Local Variable - Double */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, JInt, JInt, JDouble*, JVMTIError> GetLocalDouble;

	/* 26 : Set Local Variable - Object */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, JInt, JInt, JObject, JVMTIError> SetLocalObject;

	/* 27 : Set Local Variable - Int */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, JInt, JInt, JInt, JVMTIError> SetLocalInt;

	/* 28 : Set Local Variable - Long */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, JInt, JInt, JLong, JVMTIError> SetLocalLong;

	/* 29 : Set Local Variable - Float */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, JInt, JInt, JFloat, JVMTIError> SetLocalFloat;

	/* 30 : Set Local Variable - Double */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, JInt, JInt, JDouble, JVMTIError> SetLocalDouble;

	/* 31 : Create Raw Monitor */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, byte*, JRawMonitorID*, JVMTIError> CreateRawMonitor;

	/* 32 : Destroy Raw Monitor */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JRawMonitorID, JVMTIError> DestroyRawMonitor;

	/* 33 : Raw Monitor Enter */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JRawMonitorID, JVMTIError> RawMonitorEnter;

	/* 34 : Raw Monitor Exit */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JRawMonitorID, JVMTIError> RawMonitorExit;

	/* 35 : Raw Monitor Wait */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JRawMonitorID, JLong, JVMTIError> RawMonitorWait;

	/* 36 : Raw Monitor Notify */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JRawMonitorID, JVMTIError> RawMonitorNotify;

	/* 37 : Raw Monitor Notify All */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JRawMonitorID, JVMTIError> RawMonitorNotifyAll;

	/* 38 : Set Breakpoint */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JMethodID, JLocation, JVMTIError> SetBreakpoint;

	/* 39 : Clear Breakpoint */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JMethodID, JLocation, JVMTIError> ClearBreakpoint;

	/* 40 :  RESERVED */
	private void* _reserved40;

	/* 41 : Set Field Access Watch */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JClass, JFieldID, JVMTIError> SetFieldAccessWatch;

	/* 42 : Clear Field Access Watch */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JClass, JFieldID, JVMTIError> ClearFieldAccessWatch;

	/* 43 : Set Field Modification Watch */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JClass, JFieldID, JVMTIError> SetFieldModificationWatch;

	/* 44 : Clear Field Modification Watch */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JClass, JFieldID, JVMTIError> ClearFieldModificationWatch;

	/* 45 : Is Modifiable Class */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JClass, JBoolean*, JVMTIError> IsModifiableClass;

	/* 46 : Allocate */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JLong, byte**, JVMTIError> Allocate;

	/* 47 : Deallocate */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, byte*, JVMTIError> Deallocate;

	/* 48 : Get Class Signature */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JClass, byte**, byte**, JVMTIError> GetClassSignature;

	/* 49 : Get Class Status */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JClass, JInt*, JVMTIError> GetClassStatus;

	/* 50 : Get Source File Name */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JClass, byte**, JVMTIError> GetSourceFileName;

	/* 51 : Get Class Modifiers */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JClass, JInt*, JVMTIError> GetClassModifiers;

	/* 52 : Get Class Methods */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JClass, JInt*, JMethodID**, JVMTIError> GetClassMethods;

	/* 53 : Get Class Fields */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JClass, JInt*, JFieldID**, JVMTIError> GetClassFields;

	/* 54 : Get Implemented Interfaces */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JClass, JInt*, JClass**, JVMTIError> GetImplementedInterfaces;

	/* 55 : Is Interface */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JClass, JBoolean*, JVMTIError> IsInterface;

	/* 56 : Is Array Class */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JClass, JBoolean*, JVMTIError> IsArrayClass;

	/* 57 : Get Class Loader */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JClass, JObject*, JVMTIError> GetClassLoader;

	/* 58 : Get Object Hash Code */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JObject, JInt*, JVMTIError> GetObjectHashCode;

	/* 59 : Get Object Monitor Usage */
	//public delegate* unmanaged[Stdcall]<JVMTIEnv*, JObject, JVMTIMonitorUsage*, JVMTIError> GetObjectMonitorUsage;
	private void* _reserved59;

	/* 60 : Get Field Name (and Signature) */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JClass, JFieldID, byte**, byte**, byte**, JVMTIError> GetFieldName;

	/* 61 : Get Field Declaring Class */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JClass, JFieldID, JClass*, JVMTIError> GetFieldDeclaringClass;

	/* 62 : Get Field Modifiers */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JClass, JFieldID, JInt*, JVMTIError> GetFieldModifiers;

	/* 63 : Is Field Synthetic */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JClass, JFieldID, JBoolean*, JVMTIError> IsFieldSynthetic;

	/* 64 : Get Method Name (and Signature) */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JMethodID, byte**, byte**, byte**, JVMTIError> GetMethodName;

	/* 65 : Get Method Declaring Class */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JMethodID, JClass*, JVMTIError> GetMethodDeclaringClass;

	/* 66 : Get Method Modifiers */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JMethodID, JInt*, JVMTIError> GetMethodModifiers;

	/* 67 :  RESERVED */
	private void* _reserved67;

	/* 68 : Get Max Locals */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JMethodID, JInt*, JVMTIError> GetMaxLocals;

	/* 69 : Get Arguments Size */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JMethodID, JInt*, JVMTIError> GetArgumentsSize;

	/* 70 : Get Line Number Table */
	//public delegate* unmanaged[Stdcall]<JVMTIEnv*, JMethodID, JInt*, JVMTILineNumberEntry**, JVMTIError> GetLineNumberTable;
	private void* _reserved70;

	/* 71 : Get Method Location */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JMethodID, JLocation*, JLocation*, JVMTIError> GetMethodLocation;

	/* 72 : Get Local Variable Table */
	//public delegate* unmanaged[Stdcall]<JVMTIEnv*, JMethodID, JInt*, JVMTILocalVariableEntry**, JVMTIError> GetLocalVariableTable;
	private void* _reserved72;

	/* 73 : Set Native Method Prefix */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, byte*, JVMTIError> SetNativeMethodPrefix;

	/* 74 : Set Native Method Prefixes */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JInt, byte**, JVMTIError> SetNativeMethodPrefixes;

	/* 75 : Get Bytecodes */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JMethodID, JInt*, byte**, JVMTIError> GetBytecodes;

	/* 76 : Is Method Native */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JMethodID, JBoolean*, JVMTIError> IsMethodNative;

	/* 77 : Is Method Synthetic */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JMethodID, JBoolean*, JVMTIError> IsMethodSynthetic;

	/* 78 : Get Loaded Classes */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JInt*, JClass**, JVMTIError> GetLoadedClasses;

	/* 79 : Get Classloader Classes */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JObject, JInt*, JClass**, JVMTIError> GetClassLoaderClasses;

	/* 80 : Pop Frame */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, JVMTIError> PopFrame;

	/* 81 : Force Early Return - Object */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, JObject, JVMTIError> ForceEarlyReturnObject;

	/* 82 : Force Early Return - Int */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, JInt, JVMTIError> ForceEarlyReturnInt;

	/* 83 : Force Early Return - Long */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, JLong, JVMTIError> ForceEarlyReturnLong;

	/* 84 : Force Early Return - Float */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, JFloat, JVMTIError> ForceEarlyReturnFloat;

	/* 85 : Force Early Return - Double */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, JDouble, JVMTIError> ForceEarlyReturnDouble;

	/* 86 : Force Early Return - Void */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, JVMTIError> ForceEarlyReturnVoid;

	/* 87 : Redefine Classes */
	//public delegate* unmanaged[Stdcall]<JVMTIEnv*, JInt, JVMTIClassDefinition*, JVMTIError> RedefineClasses;
	private void* _reserved87;

	/* 88 : Get Version Number */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JInt*, JVMTIError> GetVersionNumber;

	/* 89 : Get Capabilities */
	//public delegate* unmanaged[Stdcall]<JVMTIEnv*, JVMTICapabilities*, JVMTIError> GetCapabilities;
	private void* _reserved89;

	/* 90 : Get Source Debug Extension */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JClass, byte**, JVMTIError> GetSourceDebugExtension;

	/* 91 : Is Method Obsolete */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JMethodID, JBoolean*, JVMTIError> IsMethodObsolete;

	/* 92 : Suspend Thread List */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JInt, JThread*, JVMTIError*, JVMTIError> SuspendThreadList;

	/* 93 : Resume Thread List */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JInt, JThread*, JVMTIError*, JVMTIError> ResumeThreadList;

	/* 94 :  RESERVED */
	private void* _reserved94;

	/* 95 :  RESERVED */
	private void* _reserved95;

	/* 96 :  RESERVED */
	private void* _reserved96;

	/* 97 :  RESERVED */
	private void* _reserved97;

	/* 98 :  RESERVED */
	private void* _reserved98;

	/* 99 :  RESERVED */
	private void* _reserved99;

	/* 100 : Get All Stack Traces */
	//public delegate* unmanaged[Stdcall]<JVMTIEnv*, JInt, JVMTIStackInfo**, JInt*, JVMTIError> GetAllStackTraces;
	private void* _reserved100;

	/* 101 : Get Thread List Stack Traces */
	//public delegate* unmanaged[Stdcall]<JVMTIEnv*, JInt, JThread*, JInt, JVMTIStackInfo**, JVMTIError> GetThreadListStackTraces;
	private void* _reserved101;

	/* 102 : Get Thread Local Storage */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, void**, JVMTIError> GetThreadLocalStorage;

	/* 103 : Set Thread Local Storage */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, void*, JVMTIError> SetThreadLocalStorage;

	/* 104 : Get Stack Trace */
	//public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, JInt, JInt, JVMTIFrameInfo*, JInt*, JVMTIError> GetStackTrace;
	private void* _reserved104;

	/* 105 :  RESERVED */
	private void* _reserved105;

	/* 106 : Get Tag */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JObject, JLong*, JVMTIError> GetTag;

	/* 107 : Set Tag */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JObject, JLong, JVMTIError> SetTag;

	/* 108 : Force Garbage Collection */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JVMTIError> ForceGarbageCollection;

	/* 109 : Iterate Over Objects Reachable From Object */
	//public delegate* unmanaged[Stdcall]<JVMTIEnv*, JObject, JVMTIObjectReferenceCallback, void*, JVMTIError> IterateOverObjectsReachableFromObject;
	private void* _reserved109;

	/* 110 : Iterate Over Reachable Objects */
	//public delegate* unmanaged[Stdcall]<JVMTIEnv*, JVMTIHeapRootCallback, JVMTIStackReferenceCallback, JVMTIObjectReferenceCallback, void*, JVMTIError> IterateOverReachableObjects;
	private void* _reserved110;

	/* 111 : Iterate Over Heap */
	//public delegate* unmanaged[Stdcall]<JVMTIEnv*, JVMTIHeapObjectFilter, JVMTIHeapObjectCallback, void*, JVMTIError> IterateOverHeap;
	private void* _reserved111;

	/* 112 : Iterate Over Instances Of Class */
	//public delegate* unmanaged[Stdcall]<JVMTIEnv*, JClass, JVMTIHeapObjectFilter, JVMTIHeapObjectCallback, void*, JVMTIError> IterateOverInstancesOfClass;
	private void* _reserved112;

	/* 113 :  RESERVED */
	private void* _reserved113;

	/* 114 : Get Objects With Tags */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JInt, JLong*, JInt*, JObject**, JLong**, JVMTIError> GetObjectsWithTags;

	/* 115 : Follow References */
	//public delegate* unmanaged[Stdcall]<JVMTIEnv*, JInt, JClass, JObject, JVMTIHeapCallbacks*, void*, JVMTIError> FollowReferences;
	private void* _reserved115;

	/* 116 : Iterate Through Heap */
	//public delegate* unmanaged[Stdcall]<JVMTIEnv*, JInt, JClass, JVMTIHeapCallbacks*, void*, JVMTIError> IterateThroughHeap;
	private void* _reserved116;

	/* 117 :  RESERVED */
	private void* _reserved117;

	/* 118 :  RESERVED */
	private void* _reserved118;

	/* 119 :  RESERVED */
	private void* _reserved119;

	/* 120 : Set JNI Function Table */
	//public delegate* unmanaged[Stdcall]<JVMTIEnv*, JniNativeInterface*, JVMTIError> SetJNIFunctionTable;
	private void* _reserved120;

	/* 121 : Get JNI Function Table */
	//public delegate* unmanaged[Stdcall]<JVMTIEnv*, JniNativeInterface**, JVMTIError> GetJNIFunctionTable;
	private void* _reserved121;

	/* 122 : Set Event Callbacks */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JVMTIEventCallbacks*, JInt, JVMTIError> SetEventCallbacks;

	/* 123 : Generate Events */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JVMTIEvent, JVMTIError> GenerateEvents;

	/* 124 : Get Extension Functions */
	//public delegate* unmanaged[Stdcall]<JVMTIEnv*, JInt*, JVMTIExtensionFunctionInfo**, JVMTIError> GetExtensionFunctions;
	private void* _reserved124;

	/* 125 : Get Extension Events */
	//public delegate* unmanaged[Stdcall]<JVMTIEnv*, JInt*, JVMTIExtensionEventInfo**, JVMTIError> GetExtensionEvents;
	private void* _reserved125;

	/* 126 : Set Extension Event Callback */
	//public delegate* unmanaged[Stdcall]<JVMTIEnv*, JInt, JVMTIExtensionEvent, JVMTIError> SetExtensionEventCallback;
	private void* _reserved126;

	/* 127 : Dispose Environment */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JVMTIError> DisposeEnvironment;

	/* 128 : Get Error Name */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JVMTIError, byte**, JVMTIError> GetErrorName;

	/* 129 : Get JLocation Format */
	//public delegate* unmanaged[Stdcall]<JVMTIEnv*, JVMTIJlocationFormat*, JVMTIError> GetJLocationFormat;
	private void* _reserved129;

	/* 130 : Get System Properties */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JInt*, byte***, JVMTIError> GetSystemProperties;

	/* 131 : Get System Property */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, byte*, byte**, JVMTIError> GetSystemProperty;

	/* 132 : Set System Property */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, byte*, byte*, JVMTIError> SetSystemProperty;

	/* 133 : Get Phase */
	//public delegate* unmanaged[Stdcall]<JVMTIEnv*, JVMTIPhase*, JVMTIError> GetPhase;
	private void* _reserved133;

	/* 134 : Get Current Thread CPU Timer Information */
	//public delegate* unmanaged[Stdcall]<JVMTIEnv*, JVMTITimerInfo*, JVMTIError> GetCurrentThreadCpuTimerInfo;
	private void* _reserved134;

	/* 135 : Get Current Thread CPU Time */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JLong*, JVMTIError> GetCurrentThreadCpuTime;

	/* 136 : Get Thread CPU Timer Information */
	//public delegate* unmanaged[Stdcall]<JVMTIEnv*, JVMTITimerInfo*, JVMTIError> GetThreadCpuTimerInfo;
	private void* _reserved136;

	/* 137 : Get Thread CPU Time */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, JLong*, JVMTIError> GetThreadCpuTime;

	/* 138 : Get Timer Information */
	//public delegate* unmanaged[Stdcall]<JVMTIEnv*, JVMTITimerInfo*, JVMTIError> GetTimerInfo;
	private void* _reserved138;

	/* 139 : Get Time */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JLong*, JVMTIError> GetTime;

	/* 140 : Get Potential Capabilities */
	//public delegate* unmanaged[Stdcall]<JVMTIEnv*, JVMTICapabilities*, JVMTIError> GetPotentialCapabilities;
	private void* _reserved140;

	/* 141 :  RESERVED */
	private void* _reserved141;

	/* 142 : Add Capabilities */
	//public delegate* unmanaged[Stdcall]<JVMTIEnv*, JVMTICapabilities*, JVMTIError> AddCapabilities;
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, UInt128*, JVMTIError> AddCapabilities;

	/* 143 : Relinquish Capabilities */
	//public delegate* unmanaged[Stdcall]<JVMTIEnv*, JVMTICapabilities*, JVMTIError> RelinquishCapabilities;
	private void* _reserved143;

	/* 144 : Get Available Processors */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JInt*, JVMTIError> GetAvailableProcessors;

	/* 145 : Get Class Version Numbers */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JClass, JInt*, JInt*, JVMTIError> GetClassVersionNumbers;

	/* 146 : Get Constant Pool */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JClass, JInt*, JInt*, byte**, JVMTIError> GetConstantPool;

	/* 147 : Get Environment Local Storage */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, void**, JVMTIError> GetEnvironmentLocalStorage;

	/* 148 : Set Environment Local Storage */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, void*, JVMTIError> SetEnvironmentLocalStorage;

	/* 149 : Add To Bootstrap Class Loader Search */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, byte*, JVMTIError> AddToBootstrapClassLoaderSearch;

	/* 150 : Set Verbose Flag */
	//public delegate* unmanaged[Stdcall]<JVMTIEnv*, JVMTIVerboseFlag, JBoolean, JVMTIError> SetVerboseFlag;
	private void* _reserved150;

	/* 151 : Add To System Class Loader Search */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, byte*, JVMTIError> AddToSystemClassLoaderSearch;

	/* 152 : Retransform Classes */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JInt, JClass*, JVMTIError> RetransformClasses;

	/* 153 : Get Owned Monitor Stack Depth Info */
	//public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, JInt*, JVMTIMonitorStackDepthInfo**, JVMTIError> GetOwnedMonitorStackDepthInfo;
	private void* _reserved153;

	/* 154 : Get Object Size */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JObject, JLong*, JVMTIError> GetObjectSize;

	/* 155 : Get Local Instance */
	public delegate* unmanaged[Stdcall]<JVMTIEnv*, JThread, JInt, JObject*, JVMTIError> GetLocalInstance;
}
