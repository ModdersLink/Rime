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
	/// RichPresenceModeStringMapping, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface IRichPresenceModeStringMapping
	{
		/// <remarks>
		/// ConfigurableString: 'RichPresenceConfigurableString' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// Default: { StringParameters: null, PresenceModeSID: "", PresenceModeVowelSID: "" } in Excalibur, { PresenceModeSID: "", PresenceModeVowelSID: "", StringParameters: null } in Genesis, { StringParameters: null, PresenceModeVowelSID: "", PresenceModeSID: "" } in Roboto.<br/>
		/// </remarks>
		IRichPresenceConfigurableString ConfigurableString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ComplexMode: 'RichPresenceComplexMode' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { PresenceMode: 0, PresenceModeFriends: 0 } in Excalibur, Genesis, { PresenceModeFriends: 0, PresenceMode: 0 } in Roboto.<br/>
		/// </remarks>
		IRichPresenceComplexMode ComplexMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
