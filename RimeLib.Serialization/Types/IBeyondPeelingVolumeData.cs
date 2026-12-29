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
	/// BeyondPeelingVolumeData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond.<br/>
	/// </remarks>
	public interface IBeyondPeelingVolumeData
	{
		/// <remarks>
		/// HitTransform: 'LinearTransform' in Beyond.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Beyond.<br/>
		/// </remarks>
		ILinearTransform HitTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VolumeTransform: 'LinearTransform' in Beyond.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Beyond.<br/>
		/// </remarks>
		ILinearTransform VolumeTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PeelingHitInfo: 'PeelingHitInfo' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { ApplyPeeling: false, PeelingType: 0, PeelingAreaSize: { x: 0.0, y: 0.0, z: 0.0 }, PeelingIntensity: 0.0, PeeledLimbSection: 0, CurrentLimbSectionHealthRatio: 1.0, Backface: false, DamagedByPlayerActions: true } in Beyond.<br/>
		/// </remarks>
		IPeelingHitInfo PeelingHitInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
