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
	/// SpeechEventConfiguration, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// Default of SystemSettings.Name: "SpeechEventConfiguration" in Contact.<br/>
	/// </remarks>
	public interface ISpeechEventConfiguration :
		ISystemSettings
	{
		/// <remarks>
		/// SpeechTimeRemainingRef: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef SpeechTimeRemainingRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
