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
	/// EcsRadialFocusBehaviorComponent, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IEcsRadialFocusBehaviorComponent :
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
		/// StartAngle: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 90.0 in FC25, 0.0 in FC26.<br/>
		/// </remarks>
		float StartAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ArcDistance: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 360.0 in FC25, FC26.<br/>
		/// </remarks>
		float ArcDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlowDirection: 'FocusItemFlowDirection' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		FocusItemFlowDirection FlowDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemAlignment: 'FocusItemAlignment' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		FocusItemAlignment ItemAlignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CenterBehavior: 'FallbackFocusBehavior' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		FallbackFocusBehavior CenterBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveUpAction: 'PlayerInputAction' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IPlayerInputAction? MoveUpAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveDownAction: 'PlayerInputAction' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IPlayerInputAction? MoveDownAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveLeftAction: 'PlayerInputAction' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IPlayerInputAction? MoveLeftAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveRightAction: 'PlayerInputAction' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IPlayerInputAction? MoveRightAction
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
	}
}
