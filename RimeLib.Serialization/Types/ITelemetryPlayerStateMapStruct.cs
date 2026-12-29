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
	/// TelemetryPlayerStateMapStruct, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface ITelemetryPlayerStateMapStruct :
		IDataContainer
	{
		/// <summary>
		/// The type of TelemetryPlayerStateMapStruct.Channel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMotionMachinePublicChannelData?: 'MotionMachinePublicChannelData' from Glacier.<br/>
		/// ICharacterStatePublicChannelData?: 'CharacterStatePublicChannelData' from Kingston.<br/>
		/// </remarks>
		public union ChannelUnion(IMotionMachinePublicChannelData?, ICharacterStatePublicChannelData?);

		/// <remarks>
		/// IgnoredEnums: 'TelemetryIgnoredAntEnum[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<ITelemetryIgnoredAntEnum> IgnoredEnums
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnumValueStringMap: 'TelemetryValueStringMap[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<ITelemetryValueStringMap> EnumValueStringMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Channel: 'MotionMachinePublicChannelData' in Glacier, 'CharacterStatePublicChannelData' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		ChannelUnion Channel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// State: 'TelemetryPlayerStateEnum' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		TelemetryPlayerStateEnum State
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enum: 'AntRef' in Kingston.<br/>
		/// Flags: Blittable in Kingston.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef Enum
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
