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
	/// MessagePersistenceEntityData, declared in Genesis.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis.<br/>
	/// </remarks>
	public interface IMessagePersistenceEntityData :
		IEntityData
	{
		/// <remarks>
		/// MessageCollection: 'MessageCollectionAsset' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IMessageCollectionAsset? MessageCollection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicMessageLimit: 'UInt32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 40 in Genesis.<br/>
		/// </remarks>
		uint DynamicMessageLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
