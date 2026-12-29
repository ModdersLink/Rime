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
	/// DynamicMorphComponentData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IDynamicMorphComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// MorphData: 'DynamicMorphData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IDynamicMorphData? MorphData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendShapeGeometry: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool BlendShapeGeometry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
