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
	/// CircuitBreakerEntityEngram, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface ICircuitBreakerEntityEngram :
		IEngram
	{
		/// <remarks>
		/// Systems: 'CircuitBreakerSystemEngramData[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<ICircuitBreakerSystemEngramData> Systems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TotalPower: 'Int32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		int TotalPower
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
