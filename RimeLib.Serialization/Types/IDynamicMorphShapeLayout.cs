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
	/// DynamicMorphShapeLayout, declared in Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Morrison.<br/>
	/// </remarks>
	public interface IDynamicMorphShapeLayout :
		IAsset
	{
		/// <remarks>
		/// Shapes: 'ShapeLayoutInfo[]' in Contact, Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		IList<IShapeLayoutInfo> Shapes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
