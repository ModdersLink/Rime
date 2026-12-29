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
	/// ManeuverProbabilities, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Roboto.<br/>
	/// </remarks>
	public interface IManeuverProbabilities
	{
		/// <remarks>
		/// Side: 'SideManeuversProbability' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous in Roboto.<br/>
		/// Default: { HandbrakeBlock: 1.0, SideSlam: 0.33, Pit: 0.33, Grind: 0.33 } in Roboto.<br/>
		/// </remarks>
		ISideManeuversProbability Side
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Other: 'OtherManeuversProbability' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous in Roboto.<br/>
		/// Default: { KillSwitch: 0.0 } in Roboto.<br/>
		/// </remarks>
		IOtherManeuversProbability Other
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Behind: 'BehindManeuversProbability' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Ram: 1.0 } in Roboto.<br/>
		/// </remarks>
		IBehindManeuversProbability Behind
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Front: 'FrontManeuversProbability' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Block: 0.0 } in Roboto.<br/>
		/// </remarks>
		IFrontManeuversProbability Front
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
