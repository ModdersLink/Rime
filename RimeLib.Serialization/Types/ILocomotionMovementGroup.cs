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
	/// LocomotionMovementGroup, declared in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
	/// </remarks>
	public interface ILocomotionMovementGroup
	{
		/// <remarks>
		/// MovementAnimations: 'LocomotionClipAndSpeed[]' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		IList<ILocomotionClipAndSpeed> MovementAnimations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovementGroupName: 'CString' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, none in FC26, Glacier, Madden26.<br/>
		/// Default: "Planar movement" in Excalibur, Glacier, Madden25, Morrison, Talladega, "" in FC25, FC26, Madden26.<br/>
		/// </remarks>
		string MovementGroupName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlopeRangeInDegrees: 'Vec2' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: { x: -10.0, y: 10.0 } in Excalibur, FC25, FC26, Madden25, Madden26, Morrison, Talladega, { X: -10.0, Y: 10.0 } in Glacier.<br/>
		/// </remarks>
		IVec2 SlopeRangeInDegrees
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
