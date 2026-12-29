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
	/// PamMissionDescriptionAsset, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IPamMissionDescriptionAsset :
		IAsset
	{
		/// <remarks>
		/// MissionDescription: 'PamMissionDescription' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// Default: { FlagNameHash: 0, ActiveNameSid: "", ActiveLongDescriptionSid: "", AvailableNameSid: "", AvailableLongDescriptionSid: "", ObjectiveSids: null, AvailableObjectiveSid: "", AcceptLabelSid: "", MissionTextureId: "", LoadScreenTextureId: "" } in Pamplona.<br/>
		/// </remarks>
		IPamMissionDescription MissionDescription
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
