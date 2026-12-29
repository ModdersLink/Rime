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
	/// AIThreatTargetSelector, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IAIThreatTargetSelector :
		IAITargetSelector
	{
		/// <remarks>
		/// CurrentTargetThreatIncrease: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 50.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float CurrentTargetThreatIncrease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
