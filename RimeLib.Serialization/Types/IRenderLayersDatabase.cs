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
	/// RenderLayersDatabase, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IRenderLayersDatabase :
		IAsset
	{
		/// <remarks>
		/// Layers: 'RenderLayersItem[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IRenderLayersItem?> Layers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
