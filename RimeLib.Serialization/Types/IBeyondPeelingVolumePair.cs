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
	/// BeyondPeelingVolumePair, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond.<br/>
	/// </remarks>
	public interface IBeyondPeelingVolumePair
	{
		/// <remarks>
		/// BeyondPeelingVolumeData: 'BeyondPeelingVolumeData' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { HitTransform: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } }, VolumeTransform: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } }, PeelingHitInfo: { ApplyPeeling: false, PeelingType: 0, PeelingAreaSize: { x: 0.0, y: 0.0, z: 0.0 }, PeelingIntensity: 0.0, PeeledLimbSection: 0, CurrentLimbSectionHealthRatio: 1.0, Backface: false, DamagedByPlayerActions: true } } in Beyond.<br/>
		/// </remarks>
		IBeyondPeelingVolumeData BeyondPeelingVolumeData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoneIndex: 'UInt32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		uint BoneIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
