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
	/// VelocityThresholdItem, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Incom, Kingston, Walrus, Blittable | ValueType in Glacier.<br/>
	/// </remarks>
	public interface IVelocityThresholdItem
	{
		/// <summary>
		/// The type of VelocityThresholdItem.HasReachedThresholdChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicBoolChannelRef: 'PublicBoolChannelRef' from Glacier, Kingston.<br/>
		/// </remarks>
		public union HasReachedThresholdChannelUnion(IBoolChannelData?, IPublicBoolChannelRef);

		/// <remarks>
		/// Threshold: 'Float32' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 0.0001 in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float Threshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasReachedThresholdChannel: 'BoolChannelData' in Casablanca, Incom, Walrus, 'PublicBoolChannelRef' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier, { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		HasReachedThresholdChannelUnion HasReachedThresholdChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InvertTest: 'Boolean' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool InvertTest
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
