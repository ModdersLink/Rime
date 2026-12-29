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
	/// PositionWithinAngle, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IPositionWithinAngle
	{
		/// <summary>
		/// The type of PositionWithinAngle.OwnTransform, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITransformChannelData?: 'TransformChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicTransformChannelRef: 'PublicTransformChannelRef' from Glacier, Kingston.<br/>
		/// </remarks>
		public union OwnTransformUnion(ITransformChannelData?, IPublicTransformChannelRef);

		/// <summary>
		/// The type of PositionWithinAngle.TargetTransform, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITransformChannelData?: 'TransformChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicTransformChannelRef: 'PublicTransformChannelRef' from Glacier, Kingston.<br/>
		/// </remarks>
		public union TargetTransformUnion(ITransformChannelData?, IPublicTransformChannelRef);

		/// <remarks>
		/// OwnTransform: 'TransformChannelData' in Casablanca, Incom, Walrus, 'PublicTransformChannelRef' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier, { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		OwnTransformUnion OwnTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetTransform: 'TransformChannelData' in Casablanca, Incom, Walrus, 'PublicTransformChannelRef' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier, { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		TargetTransformUnion TargetTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Items: 'PositionWithinAngleItem[]' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		IList<IPositionWithinAngleItem> Items
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
