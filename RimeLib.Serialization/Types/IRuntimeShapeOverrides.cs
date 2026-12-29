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
	/// RuntimeShapeOverrides, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IRuntimeShapeOverrides :
		IDataContainer
	{
		/// <remarks>
		/// Shapes: 'DynamicMorphShapeOverride[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IDynamicMorphShapeOverride> Shapes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShapeLayout: 'DynamicMorphShapeLayout' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IDynamicMorphShapeLayout? ShapeLayout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
