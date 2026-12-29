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
	/// FootprintCategoryGroup, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IFootprintCategoryGroup :
		IFootprintNodeBase
	{
		/// <remarks>
		/// Footprints: 'FootprintNode[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IFootprintNode?> Footprints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Category: 'FootprintCategory' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IFootprintCategory? Category
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8bf16f5c: 'SuppressSpec' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ISuppressSpec? _field_0x8bf16f5c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
