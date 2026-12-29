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
	/// ColorPickerGridWidgetData, declared in Genesis.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis.<br/>
	/// </remarks>
	public interface IColorPickerGridWidgetData :
		IMenuGridPanelWidgetData
	{
		/// <remarks>
		/// MovementOverrides: 'GridMovementOverride[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IGridMovementOverride> MovementOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsMaterialGrid: 'Boolean' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: false in Genesis.<br/>
		/// </remarks>
		bool IsMaterialGrid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
