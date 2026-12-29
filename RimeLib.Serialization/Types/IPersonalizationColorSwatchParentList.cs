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
	/// PersonalizationColorSwatchParentList, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IPersonalizationColorSwatchParentList :
		IDataContainer
	{
		/// <remarks>
		/// ColorSwatchSections: 'PersonalizationColorSwatchSectionList[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IPersonalizationColorSwatchSectionList?> ColorSwatchSections
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
