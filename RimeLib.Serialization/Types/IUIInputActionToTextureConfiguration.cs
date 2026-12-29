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
	/// UIInputActionToTextureConfiguration, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IUIInputActionToTextureConfiguration :
		IAsset
	{
		/// <remarks>
		/// PadButtonData: 'UIInputActionToTexturePadButtonData[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IUIInputActionToTexturePadButtonData> PadButtonData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PadAxisData: 'UIInputActionToTexturePadAxisData[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IUIInputActionToTexturePadAxisData> PadAxisData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
