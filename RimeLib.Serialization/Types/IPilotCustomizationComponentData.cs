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
	/// PilotCustomizationComponentData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IPilotCustomizationComponentData :
		ICharacterCustomizationComponentData
	{
		/// <remarks>
		/// ConfigCollection: 'PilotConfigCollection' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IPilotConfigCollection? ConfigCollection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmoteCustomizationBinding: 'EmoteCustomizationBinding' in Incom.<br/>
		/// Flags: Blittable in Incom.<br/>
		/// Default: { IsPlayingEmote: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EmoteAnimIndex: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Incom.<br/>
		/// </remarks>
		IEmoteCustomizationBinding EmoteCustomizationBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PoseAnimsCustomizationBinding: 'PoseAnimsCustomizationBinding' in Incom.<br/>
		/// Flags: Blittable in Incom.<br/>
		/// Default: { VictoryAnimIndex: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Incom.<br/>
		/// </remarks>
		IPoseAnimsCustomizationBinding PoseAnimsCustomizationBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmoteSlotIdToPlay: 'Int32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		int EmoteSlotIdToPlay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
