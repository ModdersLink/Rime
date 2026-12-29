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
	/// UIProfileOptionEntityResolutionData, declared in Excalibur, Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IUIProfileOptionEntityResolutionData :
		IUIProfileOptionEntityBaseData
	{
		/// <summary>
		/// The type of UIProfileOptionEntityResolutionData.ProfileOption, which differs between games.
		/// </summary>
		/// <remarks>
		/// IProfileOptionDataString?: 'ProfileOptionDataString' from Excalibur, Roboto.<br/>
		/// IProfileOptionDataResolution?: 'ProfileOptionDataResolution' from Genesis, Jupiter.<br/>
		/// </remarks>
		public union ProfileOptionUnion(IProfileOptionDataString?, IProfileOptionDataResolution?);

		/// <remarks>
		/// ProfileOption: 'ProfileOptionDataString' in Excalibur, Roboto, 'ProfileOptionDataResolution' in Genesis, Jupiter.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		ProfileOptionUnion ProfileOption
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
