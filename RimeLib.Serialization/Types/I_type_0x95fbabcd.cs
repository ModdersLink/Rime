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
	/// _type_0x95fbabcd, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface I_type_0x95fbabcd :
		I_type_0xa6a6289b
	{
		/// <remarks>
		/// ValueToSet: 'LinearTransform' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Glacier.<br/>
		/// </remarks>
		ILinearTransform ValueToSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultValue: 'QuatTransformStruct' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { TransAndScale: { X: 0.0, Y: 0.0, Z: 0.0, w: 1.0 }, Rotation: { X: 0.0, Y: 0.0, Z: 0.0, w: 1.0 } } in Glacier.<br/>
		/// </remarks>
		IQuatTransformStruct DefaultValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChannelData: 'PublicTransformChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicTransformChannelRef ChannelData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
