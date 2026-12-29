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
	/// TransformSynchronizedApply, declared in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
	/// </remarks>
	public interface ITransformSynchronizedApply :
		IEcsComponent
	{
		/// <remarks>
		/// Transform: 'Sqt' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { Scale: { x: 1.0, y: 1.0, z: 1.0 }, Quaternion: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, Translation: { x: 0.0, y: 0.0, z: 0.0 } } in Dingo, { Scale: { X: 1.0, Y: 1.0, Z: 1.0 }, Quaternion: { X: 0.0, Y: 0.0, Z: 0.0, w: 1.0 }, Translation: { X: 0.0, Y: 0.0, Z: 0.0 } } in Dingo_1.0.32.5, Glacier, { scale: { x: 1.0, y: 1.0, z: 1.0 }, quaternion: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, translation: { x: 0.0, y: 0.0, z: 0.0 } } in FC26, Madden26.<br/>
		/// </remarks>
		ISqt Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
