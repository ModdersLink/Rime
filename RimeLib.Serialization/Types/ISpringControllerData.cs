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
	/// SpringControllerData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ISpringControllerData :
		IModifierControllerData
	{
		/// <remarks>
		/// Stiffness: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 2.0 in Contact.<br/>
		/// </remarks>
		float Stiffness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Friction: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.5 in Contact.<br/>
		/// </remarks>
		float Friction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XAxisData: 'SpringAxisData' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { TrackableMovementNegativeRatio: 1.0, TrackableMovementPositiveRatio: 1.0, MaximumMovementSize: 1.0, Enabled: true, ClampMovementSize: false } in Contact.<br/>
		/// </remarks>
		ISpringAxisData XAxisData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YAxisData: 'SpringAxisData' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { TrackableMovementNegativeRatio: 1.0, TrackableMovementPositiveRatio: 1.0, MaximumMovementSize: 1.0, Enabled: true, ClampMovementSize: false } in Contact.<br/>
		/// </remarks>
		ISpringAxisData YAxisData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZAxisData: 'SpringAxisData' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { TrackableMovementNegativeRatio: 1.0, TrackableMovementPositiveRatio: 1.0, MaximumMovementSize: 1.0, Enabled: true, ClampMovementSize: false } in Contact.<br/>
		/// </remarks>
		ISpringAxisData ZAxisData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawRotationAxisData: 'SpringRotationAxisData' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { MinimumAngleThreshold: 15.0, Enabled: true } in Contact.<br/>
		/// </remarks>
		ISpringRotationAxisData YawRotationAxisData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchRotationAxisData: 'SpringRotationAxisData' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { MinimumAngleThreshold: 15.0, Enabled: true } in Contact.<br/>
		/// </remarks>
		ISpringRotationAxisData PitchRotationAxisData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpringEffectModifierHandler: 'ValueModifierHandlerData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IValueModifierHandlerData? SpringEffectModifierHandler
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
