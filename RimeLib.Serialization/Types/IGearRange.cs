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
	/// GearRange, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Kingston.<br/>
	/// </remarks>
	public interface IGearRange
	{
		/// <remarks>
		/// ReverseGears: 'RpmRange[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IRpmRange> ReverseGears
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForwardGears: 'RpmRange[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IRpmRange> ForwardGears
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrottleRange: 'ThrottleRange' in Kingston.<br/>
		/// Flags: Blittable in Kingston.<br/>
		/// Default: { ThrottleStart: 0.0, ThrottleEnd: 1.0 } in Kingston.<br/>
		/// </remarks>
		IThrottleRange ThrottleRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
