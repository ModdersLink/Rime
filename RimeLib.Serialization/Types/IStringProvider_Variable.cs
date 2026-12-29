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
	/// StringProvider_Variable, declared in Beyond, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IStringProvider_Variable :
		IStringProvider
	{
		/// <remarks>
		/// DefaultValue: 'StringProvider' in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IStringProvider? DefaultValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VariableHash: 'UInt32' in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison, Blittable in Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		uint VariableHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
