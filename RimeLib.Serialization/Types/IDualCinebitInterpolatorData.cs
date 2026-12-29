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
	/// DualCinebitInterpolatorData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IDualCinebitInterpolatorData :
		ICinebitInterpolatorData
	{
		/// <remarks>
		/// IncreaseInterpolator: 'CinebitInterpolatorData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ICinebitInterpolatorData? IncreaseInterpolator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecreaseInterpolator: 'CinebitInterpolatorData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ICinebitInterpolatorData? DecreaseInterpolator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinimumTargetChange: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.1 in Incom.<br/>
		/// </remarks>
		float MinimumTargetChange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
