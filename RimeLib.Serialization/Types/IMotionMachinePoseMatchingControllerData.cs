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
	/// MotionMachinePoseMatchingControllerData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IMotionMachinePoseMatchingControllerData :
		IMotionMachineBaseControllerData
	{
		/// <remarks>
		/// IncludedChannels: 'ChannelSetData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IChannelSetData? IncludedChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchVelocityWeight: 'Vec3' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 1.0, Y: 1.0, Z: 1.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 MatchVelocityWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchExtraChannelTranslationWeight: 'Vec3' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 1.0, Y: 1.0, Z: 1.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 MatchExtraChannelTranslationWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchAngularVelocityWeight: 'Vec3' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 1.0, Y: 1.0, Z: 1.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 MatchAngularVelocityWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchPositionWeight: 'Vec3' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 1.0, Y: 1.0, Z: 1.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 MatchPositionWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchRotationWeight: 'Vec3' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 MatchRotationWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExtraChannels: 'PublicTransformChannelRef[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IPublicTransformChannelRef> ExtraChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChildControllerExtractedInfo: 'ExtractedClipInfo[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IExtractedClipInfo> ChildControllerExtractedInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetConnectTransformChannel: 'PublicTransformChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicTransformChannelRef TargetConnectTransformChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VelocityChannel: 'PublicVec3ChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicVec3ChannelRef VelocityChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConnectTransformChannel: 'PublicTransformChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicTransformChannelRef ConnectTransformChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AngularVelocityChannel: 'PublicVec3ChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicVec3ChannelRef AngularVelocityChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PosAndRotChannel: 'PublicTransformChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicTransformChannelRef PosAndRotChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClipTrajectoryChannel: 'PublicTransformChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicTransformChannelRef ClipTrajectoryChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
