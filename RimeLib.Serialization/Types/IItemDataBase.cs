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
	/// ItemDataBase, declared in Excalibur, Madden25, Madden26, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IItemDataBase :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// ItemUI: 'ItemUiMetaData' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IItemUiMetaData? ItemUI
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Id: 'ItemDataId' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable in Excalibur, Madden25, Madden26, Talladega, Blittable | Homogeneous in Roboto.<br/>
		/// </remarks>
		IItemDataId Id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Deprecated: 'Boolean' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Madden25, Roboto, Talladega, Blittable in Madden26.<br/>
		/// </remarks>
		bool Deprecated
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Platforms: 'ItemTargetPlatform[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<ItemTargetPlatform> Platforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
