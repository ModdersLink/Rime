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
	/// CarPartFilterEntityData, declared in Genesis.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis.<br/>
	/// </remarks>
	public interface ICarPartFilterEntityData :
		IEntityData
	{
		/// <remarks>
		/// FilterItems: 'ItemData[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IItemData?> FilterItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludeFilter: 'Boolean' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: false in Genesis.<br/>
		/// </remarks>
		bool IncludeFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
