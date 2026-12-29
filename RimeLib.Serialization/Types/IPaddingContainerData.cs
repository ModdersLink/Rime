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
	/// PaddingContainerData, declared in Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus.<br/>
	/// </remarks>
	public interface IPaddingContainerData :
		IWSUIContainerEntityData
	{
		/// <remarks>
		/// Padding: 'UIElementPadding' in Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus.<br/>
		/// Default: { PaddingLeft: 0.0, PaddingRight: 0.0, PaddingTop: 0.0, PaddingBottom: 0.0 } in Incom, Walrus.<br/>
		/// </remarks>
		IUIElementPadding Padding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
