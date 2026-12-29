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
	/// ShadowExtrusionObjectData, declared in Pamplona, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona, Walrus.<br/>
	/// </remarks>
	public interface IShadowExtrusionObjectData :
		IGameObjectData
	{
		/// <remarks>
		/// ObjectExtrusions: 'ShadowExtrusionObjectInstance[]' in Pamplona, Walrus.<br/>
		/// Flags: none in Pamplona, Walrus.<br/>
		/// </remarks>
		IList<IShadowExtrusionObjectInstance> ObjectExtrusions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
