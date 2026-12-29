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
	/// RotationControllerData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IRotationControllerData :
		IModifierControllerData
	{
		/// <remarks>
		/// YawAxis: 'RotationControllerAxisData' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { Minimum: 0.0, Default: 0.0, Maximum: 360.0, FollowReferenceRotation: false } in Contact.<br/>
		/// </remarks>
		IRotationControllerAxisData YawAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchAxis: 'RotationControllerAxisData' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { Minimum: 0.0, Default: 0.0, Maximum: 360.0, FollowReferenceRotation: false } in Contact.<br/>
		/// </remarks>
		IRotationControllerAxisData PitchAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RollAxis: 'RotationControllerAxisData' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { Minimum: 0.0, Default: 0.0, Maximum: 360.0, FollowReferenceRotation: false } in Contact.<br/>
		/// </remarks>
		IRotationControllerAxisData RollAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawBlackboardInsert: 'BlackboardElementInsert' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBlackboardElementInsert? YawBlackboardInsert
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchBlackboardInsert: 'BlackboardElementInsert' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBlackboardElementInsert? PitchBlackboardInsert
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RollBlackboardInsert: 'BlackboardElementInsert' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBlackboardElementInsert? RollBlackboardInsert
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
