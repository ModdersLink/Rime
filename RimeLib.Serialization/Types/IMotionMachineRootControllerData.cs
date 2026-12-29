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
	/// MotionMachineRootControllerData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IMotionMachineRootControllerData :
		IMotionMachineBaseControllerData
	{
		/// <remarks>
		/// ExternalStateControlChannels: 'ExternalStateControlChannelsData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { _field_0xe20dd39f: { AssetRef: null }, PTMMatchTriggerChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, GoToNextChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, _field_0x8a5a0ec7: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, InterruptChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, _field_0x6bbcc0d3: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, BlendMaskChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } }, _field_0xf894db1f: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, _field_0xb422d2bc: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, StopChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, NewAIPathTriggerChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, _field_0x915425f0: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, ResetChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, _field_0xb8fc237b: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, _field_0xfa0915c7: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, PlayChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, IsLocoControlledByAnimationChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, AbortChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, ExternalStateLayerVariationChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } }, _field_0xa9761148: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, BoneAlignOverrideChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, IsPlayingNextChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, EnableBoneAlignChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, WarpClipTarget1: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, ReplicationTimeOffset: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, _field_0xa52c153a: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, _field_0x11516279: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, WarpClipTarget2: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, _field_0x7b089bce: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, _field_0x2898ca62: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, WarpClipTarget3: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, IsPlayingChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, AllowAIAimingChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } } in Glacier.<br/>
		/// </remarks>
		IExternalStateControlChannelsData ExternalStateControlChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PostPhysicsRootAntController: 'AntRef' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { AssetRef: null } in Glacier.<br/>
		/// </remarks>
		IAntRef PostPhysicsRootAntController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
