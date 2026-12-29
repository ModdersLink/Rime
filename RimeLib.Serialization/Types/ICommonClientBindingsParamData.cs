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
	/// CommonClientBindingsParamData, declared in Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus.<br/>
	/// </remarks>
	public interface ICommonClientBindingsParamData :
		ILocomotionParamBlock
	{
		/// <remarks>
		/// CommonBinding: 'CreatureCommonBinding' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// Default: { EarlyOutBranchTypes: null, WarpAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BreakoutEarly: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Incom, Walrus.<br/>
		/// </remarks>
		ICreatureCommonBinding CommonBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MiscBinding: 'CreatureMiscBinding' in Incom, Walrus.<br/>
		/// Flags: Blittable in Incom, Walrus.<br/>
		/// Default: { CurrentSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LocoSpeedMultiplier: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, G_Force: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RelativePitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PathSteering: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RelativeSteering: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RawDelatTraj: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SpeedMode: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AwarenessXTarget: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AwarenessYTarget: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Incom, Walrus.<br/>
		/// </remarks>
		ICreatureMiscBinding MiscBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
