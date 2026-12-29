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
	/// SelfTarget, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface ISelfTarget :
		IGadgetTargetType
	{
		/// <remarks>
		/// HealthRange: 'AIFloatRange' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { Max: 20.0, Min: 0.0 } in Glacier, { Min: 0.0, Max: 20.0 } in Kingston.<br/>
		/// </remarks>
		IAIFloatRange HealthRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
