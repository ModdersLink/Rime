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
	/// CharacterStateMovementInputScaling, declared in Casablanca, Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Incom, Walrus.<br/>
	/// </remarks>
	public interface ICharacterStateMovementInputScaling
	{
		/// <remarks>
		/// ForwardConstant: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 1.0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float ForwardConstant
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackwardConstant: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 1.0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float BackwardConstant
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeftConstant: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 1.0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float LeftConstant
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RightConstant: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 1.0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float RightConstant
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpHillMaxAngle: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 30.0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float UpHillMaxAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpHillModification: 'HillModification' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { MinAngle: 15.0, MaxAngle: 30.0, SpeedModifier: 1.0 } in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IHillModification UpHillModification
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DownHillModification: 'HillModification' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { MinAngle: 15.0, MaxAngle: 30.0, SpeedModifier: 1.0 } in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IHillModification DownHillModification
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
