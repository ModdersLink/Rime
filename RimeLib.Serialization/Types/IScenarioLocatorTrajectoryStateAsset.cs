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
	/// ScenarioLocatorTrajectoryStateAsset, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IScenarioLocatorTrajectoryStateAsset :
		IAntAsset
	{
		/// <summary>
		/// The type of ScenarioLocatorTrajectoryStateAsset.LocatorAsset, which differs between games.
		/// </summary>
		/// <remarks>
		/// ILocatorTrackAsset?: 'LocatorTrackAsset' from Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// Void: 'Void' from Madden26.<br/>
		/// </remarks>
		public union LocatorAssetUnion(ILocatorTrackAsset?, Void);

		/// <remarks>
		/// LocatorAsset: 'LocatorTrackAsset' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Morrison, 'Void' in Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		LocatorAssetUnion LocatorAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTick: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0.0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		float MaxTick
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
