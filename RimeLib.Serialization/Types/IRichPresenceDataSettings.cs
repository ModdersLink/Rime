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
	/// RichPresenceDataSettings, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// Default of SystemSettings.Name: "RichPresenceData" in Genesis.<br/>
	/// </remarks>
	public interface IRichPresenceDataSettings :
		ISystemSettings
	{
		/// <remarks>
		/// RichPresenceDataMappingData: 'RichPresenceModeStringMappingData' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IRichPresenceModeStringMappingData? RichPresenceDataMappingData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RichPresenceModeStrings: 'RichPresenceModeStringMapping[]' in Genesis, Roboto.<br/>
		/// Flags: none in Genesis, Roboto.<br/>
		/// </remarks>
		IList<IRichPresenceModeStringMapping> RichPresenceModeStrings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
