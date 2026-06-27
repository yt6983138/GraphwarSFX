#region Java types
global using JBoolean = bool;
global using JChar = char;
global using JFloat = float;
global using JDouble = double;
global using JInt = int;
global using JShort = short;
global using JByte = sbyte;
global using JLong = long;

global using JSize = int;

global using JObject = nint;
global using JClass = nint;
global using JMethodID = nint;
global using JFieldID = nint;
global using JString = nint;
global using JThrowable = nint;
global using JWeak = nint;

global using JArray = nint;
global using JBooleanArray = nint;
global using JByteArray = nint;
global using JCharArray = nint;
global using JShortArray = nint;
global using JIntArray = nint;
global using JLongArray = nint;
global using JFloatArray = nint;
global using JDoubleArray = nint;
global using JObjectArray = nint;

global using JThread = nint;
global using JThreadGroup = nint;
global using JLocation = long;
global using JRawMonitorID = nint;
#if WINDOWS
global using JNICall = System.Runtime.CompilerServices.CallConvStdcall;
#elif LINUX
global using JNICall = System.Runtime.CompilerServices.CallConvCdecl;
#else
#error Unsupported platform
#endif
#endregion
