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
	/// WarpClipTargetConnectFromInputData, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Incom, Kingston, Walrus, Blittable | ValueType in Glacier.<br/>
	/// </remarks>
	public interface IWarpClipTargetConnectFromInputData
	{
		/// <summary>
		/// The type of WarpClipTargetConnectFromInputData.ThrottleChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Glacier, Kingston.<br/>
		/// </remarks>
		public union ThrottleChannelUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of WarpClipTargetConnectFromInputData.StrafeChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Glacier, Kingston.<br/>
		/// </remarks>
		public union StrafeChannelUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of WarpClipTargetConnectFromInputData.MovementYawChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Glacier, Kingston.<br/>
		/// </remarks>
		public union MovementYawChannelUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <remarks>
		/// ThrottleChannel: 'FloatChannelData' in Casablanca, Incom, Walrus, 'PublicFloatChannelRef' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier, { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		ThrottleChannelUnion ThrottleChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StrafeChannel: 'FloatChannelData' in Casablanca, Incom, Walrus, 'PublicFloatChannelRef' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier, { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		StrafeChannelUnion StrafeChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Offset: 'Float32' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 4.0 in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float Offset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovementYawChannel: 'FloatChannelData' in Casablanca, Incom, Walrus, 'PublicFloatChannelRef' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier, { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		MovementYawChannelUnion MovementYawChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrottleConstantAddition: 'Float32' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float ThrottleConstantAddition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StrafeConstantAddition: 'Float32' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float StrafeConstantAddition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequireInputForUsingMovementYaw: 'Boolean' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool RequireInputForUsingMovementYaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
