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
	/// PauseAndPlayInspectorEntityData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IPauseAndPlayInspectorEntityData :
		ISpatialEntityData
	{
		/// <remarks>
		/// Input: 'FreeMoveInputData' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { MoveForwardInputConcept: 167, MoveSidewaysInputConcept: 166, MoveSpeedX: 12.0, MoveSpeedZ: 12.0, FreeMoveRadius: 5.0, MaxDistanceFromPlayer: 50.0, CursorInterpolationRate: 1.0, CursorVerticalInterpolationRate: 0.99, EnableLockToNavGraph: true } in DAI.<br/>
		/// </remarks>
		IFreeMoveInputData Input
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectionRadius: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0.25 in DAI.<br/>
		/// </remarks>
		float SelectionRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectionQueryRadius: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 10.0 in DAI.<br/>
		/// </remarks>
		float SelectionQueryRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CycleTargetIgnoreEnemyTypes: 'EnumEnemyType[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IEnumEnemyType> CycleTargetIgnoreEnemyTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
