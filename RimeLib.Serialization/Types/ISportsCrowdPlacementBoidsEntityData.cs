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
	/// SportsCrowdPlacementBoidsEntityData, declared in FC25, FC26, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26.<br/>
	/// Default of CrowdPlacementBoidsEntityData.MaxAgents: 0 in FC26.<br/>
	/// Default of CrowdPlacementBoidsEntityData.Enabled: false in FC26.<br/>
	/// Default of CrowdPlacementBaseEntityData.ColorDebugAttractorRegion: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in FC26.<br/>
	/// Default of CrowdPlacementBaseEntityData.Weight: 0 in FC26.<br/>
	/// Default of CrowdPlacementBaseEntityData.RayCastHeight: 0.0 in FC26.<br/>
	/// Default of CrowdPlacementBaseEntityData.EnableAttractors: false in FC26.<br/>
	/// Default of CrowdPlacementBaseEntityData.UseTargetTracking: false in FC26.<br/>
	/// </remarks>
	public interface ISportsCrowdPlacementBoidsEntityData :
		ICrowdPlacementBoidsEntityData
	{
		/// <summary>
		/// The type of SportsCrowdPlacementBoidsEntityData.Looping, which differs between games.
		/// </summary>
		/// <remarks>
		/// bool: 'Boolean' from FC25, Madden25, Madden26.<br/>
		/// Void: 'Void' from FC26.<br/>
		/// </remarks>
		public union LoopingUnion(bool, Void);

		/// <remarks>
		/// DefaultAnimPool: 'SwarmAnimationPool' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		ISwarmAnimationPool? DefaultAnimPool
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Looping: 'Boolean' in FC25, Madden25, Madden26, 'Void' in FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, none in FC26, Blittable in Madden26.<br/>
		/// Default: true in FC25, Madden25, Madden26.<br/>
		/// </remarks>
		LoopingUnion Looping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
