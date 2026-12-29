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
	/// AutoPlaySequence, declared in Casablanca, Pamplona, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Pamplona, Tunguska.<br/>
	/// </remarks>
	public interface IAutoPlaySequence
	{
		/// <remarks>
		/// Source: 'LinearTransform' in Casablanca, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Pamplona, Tunguska.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Pamplona, Tunguska.<br/>
		/// </remarks>
		ILinearTransform Source
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Target: 'LinearTransform' in Casablanca, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Pamplona, Tunguska.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Pamplona, Tunguska.<br/>
		/// </remarks>
		ILinearTransform Target
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SequenceGuid: 'Guid' in Casablanca, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Pamplona, Tunguska.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Casablanca, Pamplona, Tunguska.<br/>
		/// </remarks>
		Guid SequenceGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Level: 'CString' in Casablanca, Pamplona, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Pamplona, Tunguska.<br/>
		/// Default: "" in Casablanca, Pamplona, Tunguska.<br/>
		/// </remarks>
		string Level
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Checkpoint: 'CString' in Casablanca, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: "" in Casablanca, Tunguska.<br/>
		/// </remarks>
		string Checkpoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Data: 'RecordedInputData' in Casablanca, Pamplona, Tunguska.<br/>
		/// Flags: none in Casablanca, Pamplona, Tunguska.<br/>
		/// </remarks>
		IRecordedInputData? Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Length: 'Float32' in Casablanca, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Pamplona, Tunguska.<br/>
		/// Default: 0.0 in Casablanca, Pamplona, Tunguska.<br/>
		/// </remarks>
		float Length
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourceYaw: 'Float32' in Casablanca, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Pamplona, Tunguska.<br/>
		/// Default: 0.0 in Casablanca, Pamplona, Tunguska.<br/>
		/// </remarks>
		float SourceYaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourcePitch: 'Float32' in Casablanca, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Pamplona, Tunguska.<br/>
		/// Default: 0.0 in Casablanca, Pamplona, Tunguska.<br/>
		/// </remarks>
		float SourcePitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsYawPitchValid: 'Boolean' in Casablanca, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Pamplona, Tunguska.<br/>
		/// Default: false in Casablanca, Pamplona, Tunguska.<br/>
		/// </remarks>
		bool IsYawPitchValid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
