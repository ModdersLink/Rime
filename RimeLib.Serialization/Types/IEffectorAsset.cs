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
	/// EffectorAsset, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IEffectorAsset :
		ITableValueAsset
	{
		/// <remarks>
		/// Default: 'EffectorExt' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { Rotation: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, Translation: { x: 0.0, y: 0.0, z: 0.0 }, TranslationReached: { x: 0.0, y: 0.0, z: 0.0 }, OrientationReached: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, _field_0xc2b766f8: 0.0, _field_0xe1c2f97a: 0.0, _field_0x4923bf1e: 0.0, _field_0x33fd0f92: 0.0, IKTranslationHasReached: true } in Dingo, { Rotation: { X: 0.0, Y: 0.0, Z: 0.0, w: 1.0 }, Translation: { X: 0.0, Y: 0.0, Z: 0.0 }, TranslationReached: { X: 0.0, Y: 0.0, Z: 0.0 }, OrientationReached: { X: 0.0, Y: 0.0, Z: 0.0, w: 1.0 }, ReachT: 0.0, ReachR: 0.0, Pull: 0.0, Resist: 0.0, IKTranslationHasReached: true } in Dingo_1.0.32.5, Glacier, { Rotation: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, Translation: { x: 0.0, y: 0.0, z: 0.0 }, TranslationReached: { x: 0.0, y: 0.0, z: 0.0 }, OrientationReached: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, ReachT: 0.0, ReachR: 0.0, Pull: 0.0, Resist: 0.0, IKTranslationHasReached: true } in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IEffectorExt Default
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
