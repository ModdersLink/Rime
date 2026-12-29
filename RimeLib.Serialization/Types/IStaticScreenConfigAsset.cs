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
	/// StaticScreenConfigAsset, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IStaticScreenConfigAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Textures: 'TextureAsset[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<ITextureAsset?> Textures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RootWidget: 'RimeWidgetBlueprint' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IRimeWidgetBlueprint? RootWidget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScreenData: 'RimeScreenData' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IRimeScreenData? ScreenData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
