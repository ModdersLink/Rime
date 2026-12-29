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
	/// PamMissionDescriptionData, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IPamMissionDescriptionData :
		IDataContainer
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

		/// <remarks>
		/// Reputation: 'Int32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 0 in Pamplona.<br/>
		/// </remarks>
		int Reputation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Currency: 'Int32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 0 in Pamplona.<br/>
		/// </remarks>
		int Currency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
