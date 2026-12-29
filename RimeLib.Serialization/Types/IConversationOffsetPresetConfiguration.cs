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
	/// ConversationOffsetPresetConfiguration, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// Default of SystemSettings.Name: "ConversationOffsetPreset" in Contact.<br/>
	/// </remarks>
	public interface IConversationOffsetPresetConfiguration :
		ISystemSettings
	{
		/// <remarks>
		/// OffsetPresetGlobalAsset: 'OffsetPresetGlobalAsset' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IOffsetPresetGlobalAsset? OffsetPresetGlobalAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
