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
	/// EcsMeasurePointComponent, declared in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
	/// </remarks>
	public interface IEcsMeasurePointComponent :
		IEcsComponent
	{
		/// <remarks>
		/// SnappedEntity: 'EcsEntityHandle' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { State: 0 } in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IEcsEntityHandle SnappedEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeasurePoint: 'MeasurePoint' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { SnapPosOverride: { x: 0.0, y: 0.0, z: 0.0 }, SnapType: 0, SnapId: 0 } in Dingo, FC26, Madden26, { SnapPosOverride: { X: 0.0, Y: 0.0, Z: 0.0 }, SnapId: 0, SnapType: 0 } in Dingo_1.0.32.5, { SnapPosOverride: { X: 0.0, Y: 0.0, Z: 0.0 }, SnapType: 0, SnapId: 0 } in Glacier.<br/>
		/// </remarks>
		IMeasurePoint MeasurePoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
