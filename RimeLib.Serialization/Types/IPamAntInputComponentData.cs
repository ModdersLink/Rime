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
	/// PamAntInputComponentData, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IPamAntInputComponentData :
		IAntInputComponentData
	{
		/// <remarks>
		/// AntInputBinding: 'PamAntInputBinding' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// Default: { EnableGamepad: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnableKeyboardMouse: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Pamplona.<br/>
		/// </remarks>
		IPamAntInputBinding AntInputBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
