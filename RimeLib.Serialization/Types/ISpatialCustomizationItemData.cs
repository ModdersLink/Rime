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
	/// SpatialCustomizationItemData, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface ISpatialCustomizationItemData :
		IVisualCustomizationItemData,
		ICustomizationItemData
	{
		/// <remarks>
		/// Location: 'ItemLocation' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0 in Genesis.<br/>
		/// </remarks>
		ItemLocation Location
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
