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
	/// SupportInfo, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Kingston, Blittable | ValueType in Glacier.<br/>
	/// </remarks>
	public interface ISupportInfo
	{
		/// <summary>
		/// The type of SupportInfo.SupportedChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca.<br/>
		/// IPublicBoolChannelRef: 'PublicBoolChannelRef' from Glacier.<br/>
		/// ICharacterStatePublicBoolChannelData?: 'CharacterStatePublicBoolChannelData' from Kingston.<br/>
		/// </remarks>
		public union SupportedChannelUnion(IBoolChannelData?, IPublicBoolChannelRef, ICharacterStatePublicBoolChannelData?);

		/// <summary>
		/// The type of SupportInfo.DistanceToGroundChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Glacier.<br/>
		/// ICharacterStatePublicFloatChannelData?: 'CharacterStatePublicFloatChannelData' from Kingston.<br/>
		/// </remarks>
		public union DistanceToGroundChannelUnion(IFloatChannelData?, IPublicFloatChannelRef, ICharacterStatePublicFloatChannelData?);

		/// <summary>
		/// The type of SupportInfo.GroundNormalChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3ChannelData?: 'Vec3ChannelData' from Casablanca.<br/>
		/// IPublicVec3ChannelRef: 'PublicVec3ChannelRef' from Glacier.<br/>
		/// ICharacterStatePublicVec3ChannelData?: 'CharacterStatePublicVec3ChannelData' from Kingston.<br/>
		/// </remarks>
		public union GroundNormalChannelUnion(IVec3ChannelData?, IPublicVec3ChannelRef, ICharacterStatePublicVec3ChannelData?);

		/// <summary>
		/// The type of SupportInfo.GroundVelocityChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3ChannelData?: 'Vec3ChannelData' from Casablanca.<br/>
		/// IPublicVec3ChannelRef: 'PublicVec3ChannelRef' from Glacier.<br/>
		/// ICharacterStatePublicVec3ChannelData?: 'CharacterStatePublicVec3ChannelData' from Kingston.<br/>
		/// </remarks>
		public union GroundVelocityChannelUnion(IVec3ChannelData?, IPublicVec3ChannelRef, ICharacterStatePublicVec3ChannelData?);

		/// <summary>
		/// The type of SupportInfo.GroundMaterialChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPublicIntChannelRef: 'PublicIntChannelRef' from Glacier.<br/>
		/// ICharacterStatePublicIntChannelData?: 'CharacterStatePublicIntChannelData' from Kingston.<br/>
		/// </remarks>
		public union GroundMaterialChannelUnion(IPublicIntChannelRef, ICharacterStatePublicIntChannelData?);

		/// <remarks>
		/// SupportedChannel: 'BoolChannelData' in Casablanca, 'PublicBoolChannelRef' in Glacier, 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		SupportedChannelUnion SupportedChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceToGroundChannel: 'FloatChannelData' in Casablanca, 'PublicFloatChannelRef' in Glacier, 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		DistanceToGroundChannelUnion DistanceToGroundChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroundNormalChannel: 'Vec3ChannelData' in Casablanca, 'PublicVec3ChannelRef' in Glacier, 'CharacterStatePublicVec3ChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		GroundNormalChannelUnion GroundNormalChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroundVelocityChannel: 'Vec3ChannelData' in Casablanca, 'PublicVec3ChannelRef' in Glacier, 'CharacterStatePublicVec3ChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		GroundVelocityChannelUnion GroundVelocityChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttachIdChannel: 'PublicIntChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicIntChannelRef AttachIdChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttachModeChannel: 'PublicIntChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicIntChannelRef AttachModeChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroundMaterialChannel: 'PublicIntChannelRef' in Glacier, 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: Blittable in Glacier, none in Kingston.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		GroundMaterialChannelUnion GroundMaterialChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateAttachInfoChannel: 'PublicBoolChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicBoolChannelRef UpdateAttachInfoChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalGroundVelocityChannel: 'PublicVec3ChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicVec3ChannelRef LocalGroundVelocityChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8281e85d: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0x8281e85d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
