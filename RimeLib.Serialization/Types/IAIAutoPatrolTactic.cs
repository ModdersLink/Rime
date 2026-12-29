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
	/// AIAutoPatrolTactic, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IAIAutoPatrolTactic :
		ITacticBase
	{
		/// <remarks>
		/// WaitTimeInterval: 'FloatInterval' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { Min: 0.0, Max: 1.0 } in Casablanca.<br/>
		/// </remarks>
		IFloatInterval WaitTimeInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PerimeterPathLengthInterval: 'FloatInterval' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { Min: 0.0, Max: 1.0 } in Casablanca.<br/>
		/// </remarks>
		IFloatInterval PerimeterPathLengthInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
