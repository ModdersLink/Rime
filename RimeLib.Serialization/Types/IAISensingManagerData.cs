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
	/// AISensingManagerData, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IAISensingManagerData :
		IAIManagerBaseData
	{
		/// <remarks>
		/// AITypeNoSensingHack: 'AISpecialization' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IAISpecialization? AITypeNoSensingHack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DropSensedCharacterTime: 'Float32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 5.0 in Pamplona.<br/>
		/// </remarks>
		float DropSensedCharacterTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
