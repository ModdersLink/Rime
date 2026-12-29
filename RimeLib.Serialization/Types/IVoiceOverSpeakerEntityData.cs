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
	/// VoiceOverSpeakerEntityData, declared in Beyond, Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, Morrison.<br/>
	/// </remarks>
	public interface IVoiceOverSpeakerEntityData :
		IEntityData
	{
		/// <remarks>
		/// Transform: 'LinearTransform' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		ILinearTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocChar: 'LocalizedCharacter' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		ILocalizedCharacter? LocChar
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Parameters: 'CString[]' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: none in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		IList<string> Parameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OcclusionValue: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -1.0 in DAI.<br/>
		/// </remarks>
		float OcclusionValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
