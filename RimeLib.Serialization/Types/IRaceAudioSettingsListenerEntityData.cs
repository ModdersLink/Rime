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
	/// RaceAudioSettingsListenerEntityData, declared in Excalibur, Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IRaceAudioSettingsListenerEntityData :
		IEntityData
	{
		/// <remarks>
		/// FloatProfileOptions: 'RaceAudioFloatProfileOption[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IRaceAudioFloatProfileOption?> FloatProfileOptions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoolProfileOptions: 'RaceAudioBoolProfileOption[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IRaceAudioBoolProfileOption?> BoolProfileOptions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnumProfileOptions: 'RaceAudioEnumProfileOption[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IRaceAudioEnumProfileOption?> EnumProfileOptions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
