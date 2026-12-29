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
	/// NewItemInfoProviderEntityData, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface INewItemInfoProviderEntityData :
		IEntityData
	{
		/// <remarks>
		/// TrackedOwnershipLevel: 'ItemOwnershipLevel' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0 in Roboto.<br/>
		/// </remarks>
		ItemOwnershipLevel TrackedOwnershipLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemType: 'TypeInfoRef' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// Default: { TypeInfo: null, Asset: null } in Roboto.<br/>
		/// </remarks>
		ITypeInfoRef ItemType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Item: 'ItemWrt' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IItemWrt? Item
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
