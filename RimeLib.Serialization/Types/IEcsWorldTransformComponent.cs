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
	/// EcsWorldTransformComponent, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IEcsWorldTransformComponent :
		IEcsComponent
	{
		/// <remarks>
		/// WorldTransform: 'Sqt' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { scale: { x: 1.0, y: 1.0, z: 1.0 }, quaternion: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, translation: { x: 0.0, y: 0.0, z: 0.0 } } in Beyond, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, { Scale: { x: 1.0, y: 1.0, z: 1.0 }, Quaternion: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, Translation: { x: 0.0, y: 0.0, z: 0.0 } } in Dingo, { Scale: { X: 1.0, Y: 1.0, Z: 1.0 }, Quaternion: { X: 0.0, Y: 0.0, Z: 0.0, w: 1.0 }, Translation: { X: 0.0, Y: 0.0, Z: 0.0 } } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		ISqt WorldTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
