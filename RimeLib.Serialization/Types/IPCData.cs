///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// PCData, declared in Incom, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Incom, PVZGW3.<br/>
	/// </remarks>
	public interface IPCData
	{
		/// <remarks>
		/// Secret: 'CString' in Incom, PVZGW3.<br/>
		/// Flags: LayoutImmutable in Incom, PVZGW3.<br/>
		/// Default: "invalidSecret" in Incom, PVZGW3.<br/>
		/// </remarks>
		string Secret
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequestTimeout: 'UInt32' in Incom, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3.<br/>
		/// Default: 10000 in Incom, PVZGW3.<br/>
		/// </remarks>
		uint RequestTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
