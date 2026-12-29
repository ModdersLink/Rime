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
	/// AiManeuverManagerEntityData, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface IAiManeuverManagerEntityData :
		IEntityData
	{
		/// <remarks>
		/// StartingCriterias: 'StartManeuverCriterias' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Grind: { Ram: 0, Side: 0, MinMPH: 0.0, OtherSide: 0, Block: 0, SideSlam: 0, Grind: 0, Behind: 0, Front: 0, KillSwitch: 0, HandbrakeBlock: 0, Rhino: 0, RhinoRam: 0, MaxMPH: 1000.0 }, Ram: { Ram: 0, Side: 0, MinMPH: 0.0, OtherSide: 0, Block: 0, SideSlam: 0, Grind: 0, Behind: 0, Front: 0, KillSwitch: 0, HandbrakeBlock: 0, Rhino: 0, RhinoRam: 0, MaxMPH: 1000.0 }, RhinoRam: { Ram: 0, Side: 0, MinMPH: 0.0, OtherSide: 0, Block: 0, SideSlam: 0, Grind: 0, Behind: 0, Front: 0, KillSwitch: 0, HandbrakeBlock: 0, Rhino: 0, RhinoRam: 0, MaxMPH: 1000.0 }, HandbrakeBlock: { Ram: 0, Side: 0, MinMPH: 0.0, OtherSide: 0, Block: 0, SideSlam: 0, Grind: 0, Behind: 0, Front: 0, KillSwitch: 0, HandbrakeBlock: 0, Rhino: 0, RhinoRam: 0, MaxMPH: 1000.0 }, KillSwitch: { Ram: 0, Side: 0, MinMPH: 0.0, OtherSide: 0, Block: 0, SideSlam: 0, Grind: 0, Behind: 0, Front: 0, KillSwitch: 0, HandbrakeBlock: 0, Rhino: 0, RhinoRam: 0, MaxMPH: 1000.0 }, Block: { Ram: 0, Side: 0, MinMPH: 0.0, OtherSide: 0, Block: 0, SideSlam: 0, Grind: 0, Behind: 0, Front: 0, KillSwitch: 0, HandbrakeBlock: 0, Rhino: 0, RhinoRam: 0, MaxMPH: 1000.0 }, SideSlam: { Ram: 0, Side: 0, MinMPH: 0.0, OtherSide: 0, Block: 0, SideSlam: 0, Grind: 0, Behind: 0, Front: 0, KillSwitch: 0, HandbrakeBlock: 0, Rhino: 0, RhinoRam: 0, MaxMPH: 1000.0 } } in Roboto.<br/>
		/// </remarks>
		IStartManeuverCriterias StartingCriterias
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageScaling: 'ManeuverDamageScaling' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Pit: { DamageScaleFactor: 1.0 }, Grind: { DamageScaleFactor: 1.0 }, Ram: { DamageScaleFactor: 1.0 }, RhinoRam: { DamageScaleFactor: 1.0 }, HandbrakeBlock: { DamageScaleFactor: 1.0 }, KillSwitch: { DamageScaleFactor: 1.0 }, Block: { DamageScaleFactor: 1.0 }, SideSlam: { DamageScaleFactor: 1.0 } } in Roboto.<br/>
		/// </remarks>
		IManeuverDamageScaling DamageScaling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultProbabilities: 'ManeuverProbabilities' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Side: { HandbrakeBlock: 1.0, SideSlam: 0.33, Pit: 0.33, Grind: 0.33 }, Other: { KillSwitch: 0.0 }, Behind: { Ram: 1.0 }, Front: { Block: 0.0 } } in Roboto.<br/>
		/// </remarks>
		IManeuverProbabilities DefaultProbabilities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KillswitchJammerRadius: 'Float32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 10.0 in Roboto.<br/>
		/// </remarks>
		float KillswitchJammerRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ManeuverTimeOut: 'Float32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 15.0 in Roboto.<br/>
		/// </remarks>
		float ManeuverTimeOut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultKillswitchDuration: 'Float32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 3.0 in Roboto.<br/>
		/// </remarks>
		float DefaultKillswitchDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultManeuverCooldownTime: 'Float32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 5.0 in Roboto.<br/>
		/// </remarks>
		float DefaultManeuverCooldownTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AheadRhinoOffset: 'Float32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: -7.0 in Roboto.<br/>
		/// </remarks>
		float AheadRhinoOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KillswitchJammerActive: 'Boolean' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: false in Roboto.<br/>
		/// </remarks>
		bool KillswitchJammerActive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ManeuversEnabled: 'Boolean' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: true in Roboto.<br/>
		/// </remarks>
		bool ManeuversEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
