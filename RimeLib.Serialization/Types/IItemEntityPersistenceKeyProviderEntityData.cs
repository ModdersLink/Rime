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
	/// ItemEntityPersistenceKeyProviderEntityData, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface IItemEntityPersistenceKeyProviderEntityData :
		IEntityData
	{
		/// <remarks>
		/// PersistenceKeyHash: 'UInt32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0 in Roboto.<br/>
		/// </remarks>
		uint PersistenceKeyHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PersistenceKeys: 'ItemEntityPersistenceKeys' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IItemEntityPersistenceKeys? PersistenceKeys
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
