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
	/// EcsLinearFocusBehaviorComponent, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IEcsLinearFocusBehaviorComponent :
		IEcsComponent
	{
		/// <remarks>
		/// MoveFocusAction: 'PlayerInputAction' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IPlayerInputAction? MoveFocusAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FocusMode: 'FocusPlayerMode' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		FocusPlayerMode FocusMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerIdMask: 'UInt32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		uint PlayerIdMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultFocusIndex: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int DefaultFocusIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FocusedIndex: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int FocusedIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FocusedEntity: 'EcsEntityHandle' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { State: 0 } in FC25, FC26.<br/>
		/// </remarks>
		IEcsEntityHandle FocusedEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FocusData_Multi: 'FocusGroup_MultiData' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Player6: { FocusedEntity: { State: 0 }, DefaultFocusIndex: 0, FocusedIndex: 0 }, Player0: { FocusedEntity: { State: 0 }, DefaultFocusIndex: 0, FocusedIndex: 0 }, Player5: { FocusedEntity: { State: 0 }, DefaultFocusIndex: 0, FocusedIndex: 0 }, Player3: { FocusedEntity: { State: 0 }, DefaultFocusIndex: 0, FocusedIndex: 0 }, Player7: { FocusedEntity: { State: 0 }, DefaultFocusIndex: 0, FocusedIndex: 0 }, Player1: { FocusedEntity: { State: 0 }, DefaultFocusIndex: 0, FocusedIndex: 0 }, Player2: { FocusedEntity: { State: 0 }, DefaultFocusIndex: 0, FocusedIndex: 0 }, Player4: { FocusedEntity: { State: 0 }, DefaultFocusIndex: 0, FocusedIndex: 0 } } in FC25, FC26.<br/>
		/// </remarks>
		IFocusGroup_MultiData FocusData_Multi
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FocusData_Group: 'FocusGroup_GroupData' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Group6: { FocusedEntity: { State: 0 }, DefaultFocusIndex: 0, FocusedIndex: 0 }, Group0: { FocusedEntity: { State: 0 }, DefaultFocusIndex: 0, FocusedIndex: 0 }, Group5: { FocusedEntity: { State: 0 }, DefaultFocusIndex: 0, FocusedIndex: 0 }, Group3: { FocusedEntity: { State: 0 }, DefaultFocusIndex: 0, FocusedIndex: 0 }, Group7: { FocusedEntity: { State: 0 }, DefaultFocusIndex: 0, FocusedIndex: 0 }, Group1: { FocusedEntity: { State: 0 }, DefaultFocusIndex: 0, FocusedIndex: 0 }, Group2: { FocusedEntity: { State: 0 }, DefaultFocusIndex: 0, FocusedIndex: 0 }, Group4: { FocusedEntity: { State: 0 }, DefaultFocusIndex: 0, FocusedIndex: 0 } } in FC25, FC26.<br/>
		/// </remarks>
		IFocusGroup_GroupData FocusData_Group
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroupAssignment: 'FocusGroup_GroupAssignment' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Player6: 9, Player0: 0, Player5: 9, Player3: 9, Player7: 9, Player1: 9, Player2: 9, Player4: 9 } in FC25, FC26.<br/>
		/// </remarks>
		IFocusGroup_GroupAssignment GroupAssignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConsumeInputBehavior: 'EcsFocusGroupConsumeInputBehavior' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 1 in FC25, FC26.<br/>
		/// </remarks>
		EcsFocusGroupConsumeInputBehavior ConsumeInputBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Orientation: 'FocusItemOrientation' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 2 in FC25, FC26.<br/>
		/// </remarks>
		FocusItemOrientation Orientation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Wrap: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: true in FC25, false in FC26.<br/>
		/// </remarks>
		bool Wrap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveNextAction: 'PlayerInputAction' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IPlayerInputAction? MoveNextAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovePreviousAction: 'PlayerInputAction' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IPlayerInputAction? MovePreviousAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveAnalogAction: 'PlayerInputAction' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IPlayerInputAction? MoveAnalogAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreviousDirection: 'Vec2' in FC25, FC26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: { x: -1.0, y: 0.0 } in FC25, FC26.<br/>
		/// </remarks>
		IVec2 PreviousDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NextDirection: 'Vec2' in FC25, FC26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: { x: 1.0, y: 0.0 } in FC25, FC26.<br/>
		/// </remarks>
		IVec2 NextDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnalogThreshold: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 45.0 in FC25, FC26.<br/>
		/// </remarks>
		float AnalogThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
