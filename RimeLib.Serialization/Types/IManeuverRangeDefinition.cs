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
	/// ManeuverRangeDefinition, declared in Excalibur, Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Excalibur, Genesis, Jupiter, Blittable | Homogeneous | ValueType in Roboto.<br/>
	/// </remarks>
	public interface IManeuverRangeDefinition
	{
		/// <remarks>
		/// LowEnd: 'ManeuverDefinition' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { CooldownTime: 0.0, MinTime: 0.0, MaxTime: 0.0 } in Excalibur, { MinTime: 0.0, MaxTime: 0.0, CooldownTime: 0.0 } in Genesis, Jupiter, { CooldownTime: 0.0, MaxTime: 0.0, MinTime: 0.0 } in Roboto.<br/>
		/// </remarks>
		IManeuverDefinition LowEnd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HighEnd: 'ManeuverDefinition' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { CooldownTime: 0.0, MinTime: 0.0, MaxTime: 0.0 } in Excalibur, { MinTime: 0.0, MaxTime: 0.0, CooldownTime: 0.0 } in Genesis, Jupiter, { CooldownTime: 0.0, MaxTime: 0.0, MinTime: 0.0 } in Roboto.<br/>
		/// </remarks>
		IManeuverDefinition HighEnd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
