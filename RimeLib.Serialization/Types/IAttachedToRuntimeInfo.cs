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
	/// AttachedToRuntimeInfo, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IAttachedToRuntimeInfo
	{
		/// <summary>
		/// The type of AttachedToRuntimeInfo.AttachedObject, which differs between games.
		/// </summary>
		/// <remarks>
		/// INetworkedAttachedToRuntimeInfo: 'NetworkedAttachedToRuntimeInfo' from Glacier.<br/>
		/// uint: 'UInt32' from Kingston.<br/>
		/// </remarks>
		public union AttachedObjectUnion(INetworkedAttachedToRuntimeInfo, uint);

		/// <remarks>
		/// AttachedObject: 'NetworkedAttachedToRuntimeInfo' in Glacier, 'UInt32' in Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: { Id: { Id: 1048575 } } in Glacier, 0 in Kingston.<br/>
		/// </remarks>
		AttachedObjectUnion AttachedObject
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttachedChannel: 'TransformChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } in Glacier.<br/>
		/// </remarks>
		ITransformChannelRef AttachedChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x19160a42: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Kingston.<br/>
		/// </remarks>
		bool _field_0x19160a42
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
